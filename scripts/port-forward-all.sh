#!/bin/bash
# Port forward all services to localhost

echo "🚀 Port forwarding all FlashX services..."
echo ""
echo "   API:        http://localhost:5007"
echo "   PostgreSQL: localhost:5432"
echo "   RabbitMQ:   localhost:5672 (AMQP)"
echo "               http://localhost:15672 (Management UI)"
echo ""
echo "   Press Ctrl+C to stop all"
echo ""

# Start port-forwards in background
kubectl port-forward svc/flashx-api 5007:80 -n flashx &
PID_API=$!

kubectl port-forward svc/postgres 5432:5432 -n flashx &
PID_POSTGRES=$!

kubectl port-forward svc/rabbitmq 5672:5672 15672:15672 -n flashx &
PID_RABBITMQ=$!

# Handle Ctrl+C to kill all background processes
trap "echo ''; echo 'Stopping all port-forwards...'; kill $PID_API $PID_POSTGRES $PID_RABBITMQ 2>/dev/null; exit 0" SIGINT SIGTERM

echo "All services are now accessible locally."
echo ""

# Wait for all background processes
wait

