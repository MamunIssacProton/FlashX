#!/bin/bash
# Port forward FlashX API to localhost:5007

echo "🌐 Port forwarding FlashX API..."
echo "   Local:  http://localhost:5007"
echo "   Press Ctrl+C to stop"
echo ""

kubectl port-forward svc/flashx-api 5007:80 -n flashx

