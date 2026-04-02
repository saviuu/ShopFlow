#!/bin/bash
set -e

echo "========================================="
echo "  ShopFlow - Project Setup"
echo "========================================="
echo ""

# Check prerequisites
echo "Checking prerequisites..."

if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK not found. Install from: https://dotnet.microsoft.com/download"
    exit 1
fi
echo "✅ .NET SDK: $(dotnet --version)"

if ! command -v docker &> /dev/null; then
    echo "❌ Docker not found."
    exit 1
fi
echo "✅ Docker: $(docker --version | cut -d' ' -f3)"

if ! command -v node &> /dev/null; then
    echo "⚠️  Node.js not found (needed later for React frontend)"
else
    echo "✅ Node.js: $(node --version)"
fi

echo ""

# Create solution file
echo "Creating .NET solution..."
dotnet new sln -n ShopFlow --force

dotnet sln add src/BuildingBlocks/ShopFlow.Shared/ShopFlow.Shared.csproj
dotnet sln add src/BuildingBlocks/ShopFlow.MessageBus/ShopFlow.MessageBus.csproj
dotnet sln add src/Services/Identity/ShopFlow.Identity.Api/ShopFlow.Identity.Api.csproj

echo ""
echo "Restoring packages..."
dotnet restore

echo ""
echo "========================================="
echo "  Setup complete!"
echo "========================================="
echo ""
echo "Next steps:"
echo "  1. Start infrastructure:"
echo "     docker compose up -d shopflow-postgres shopflow-redis shopflow-rabbitmq"
echo ""
echo "  2. Wait for services to be healthy:"
echo "     docker compose ps"
echo ""
echo "  3. Create initial migration:"
echo "     cd src/Services/Identity/ShopFlow.Identity.Api"
echo "     dotnet ef migrations add InitialCreate"
echo ""
echo "  4. Run Identity Service:"
echo "     dotnet run"
echo ""
echo "  5. Open Swagger UI:"
echo "     http://localhost:5100/swagger"
echo ""
echo "  6. RabbitMQ Management:"
echo "     http://localhost:15672 (shopflow / shopflow_dev_2024)"
echo ""
