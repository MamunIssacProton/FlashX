#!/bin/bash
# Port forward RabbitMQ to localhost

echo "🐰 Port forwarding RabbitMQ..."
echo "   AMQP:       localhost:5672"
echo "   Management: http://localhost:15672"
echo "   Username:   flashx"
echo "   Password:   flashx123"
echo ""
echo "   Press Ctrl+C to stop"
echo ""

# Forward both AMQP and Management ports
kubectl port-forward svc/rabbitmq 5672:5672 15672:15672 -n flashx

