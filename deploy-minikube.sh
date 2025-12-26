#!/bin/bash
set -e

echo "🚀 FlashX Minikube Deployment Script"
echo "======================================"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Check if minikube is running
if ! minikube status | grep -q "Running"; then
    echo -e "${YELLOW}⚠️  Minikube is not running. Starting minikube...${NC}"
    minikube start
fi

# Point docker to minikube's docker daemon
echo -e "${GREEN}📦 Configuring Docker to use Minikube...${NC}"
eval $(minikube docker-env)

# Build Docker images
echo -e "${GREEN}🔨 Building Docker images...${NC}"

echo "Building flashx-api..."
docker build -f api/Dockerfile -t flashx-api:latest ./api

echo "Building flashx-worker..."
docker build -f worker/Dockerfile -t flashx-worker:latest .

# Apply Kubernetes manifests
echo -e "${GREEN}☸️  Applying Kubernetes manifests...${NC}"

# Create namespace first
kubectl apply -f k8s/namespace.yaml

# Apply config and secrets
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/secrets.yaml
kubectl apply -f k8s/db-init-configmap.yaml

# Deploy infrastructure
echo "Deploying PostgreSQL..."
kubectl apply -f k8s/postgres.yaml

echo "Deploying RabbitMQ..."
kubectl apply -f k8s/rabbitmq.yaml

# Wait for infrastructure to be ready
echo -e "${YELLOW}⏳ Waiting for PostgreSQL to be ready...${NC}"
kubectl wait --for=condition=ready pod -l app=postgres -n flashx --timeout=120s

echo -e "${YELLOW}⏳ Waiting for RabbitMQ to be ready...${NC}"
kubectl wait --for=condition=ready pod -l app=rabbitmq -n flashx --timeout=120s

# Deploy applications
echo "Deploying FlashX API..."
kubectl apply -f k8s/api.yaml

echo "Deploying FlashX Worker..."
kubectl apply -f k8s/worker.yaml

# Wait for apps to be ready
echo -e "${YELLOW}⏳ Waiting for applications to be ready...${NC}"
kubectl wait --for=condition=ready pod -l app=flashx-api -n flashx --timeout=120s || true
kubectl wait --for=condition=ready pod -l app=flashx-worker -n flashx --timeout=120s || true

# Get service URLs
echo ""
echo -e "${GREEN}✅ Deployment Complete!${NC}"
echo "======================================"
echo ""
echo "📊 Pod Status:"
kubectl get pods -n flashx
echo ""
echo "🌐 Services:"
kubectl get svc -n flashx
echo ""

# Get API URL
API_URL=$(minikube service flashx-api -n flashx --url 2>/dev/null || echo "pending")
echo -e "🔗 API URL: ${GREEN}${API_URL}${NC}"

# Get RabbitMQ Management URL (optional port-forward)
echo ""
echo "📝 Useful Commands:"
echo "  - View logs:        kubectl logs -f -l app=flashx-api -n flashx"
echo "  - View worker logs: kubectl logs -f -l app=flashx-worker -n flashx"
echo "  - RabbitMQ UI:      kubectl port-forward svc/rabbitmq 15672:15672 -n flashx"
echo "  - API port-forward: kubectl port-forward svc/flashx-api 5007:80 -n flashx"
echo ""
echo "🔧 To enable KEDA autoscaling:"
echo "  1. helm repo add kedacore https://kedacore.github.io/charts"
echo "  2. helm install keda kedacore/keda --namespace keda --create-namespace"
echo "  3. kubectl apply -f k8s/keda-scaledobject.yaml"

