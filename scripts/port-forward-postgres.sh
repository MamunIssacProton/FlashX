#!/bin/bash
# Port forward PostgreSQL to localhost:5432

echo "🐘 Port forwarding PostgreSQL..."
echo "   Host:     localhost"
echo "   Port:     5432"
echo "   Database: flashx"
echo "   Username: flashx"
echo "   Password: flashx123"
echo ""
echo "   Press Ctrl+C to stop"
echo ""

kubectl port-forward svc/postgres 5432:5432 -n flashx

