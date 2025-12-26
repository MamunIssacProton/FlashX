# FlashX Project Setup Guide

This guide walks you through setting up and running the FlashX application locally using Kubernetes (Minikube).

---

## Prerequisites

Ensure you have the following installed on your machine:

| Tool                   | Purpose                        | Installation                                                 |
| ---------------------- | ------------------------------ | ------------------------------------------------------------ |
| **Docker**             | Container runtime              | [Install Docker](https://docs.docker.com/get-docker/)        |
| **Minikube**           | Local Kubernetes cluster       | [Install Minikube](https://minikube.sigs.k8s.io/docs/start/) |
| **kubectl**            | Kubernetes CLI                 | [Install kubectl](https://kubernetes.io/docs/tasks/tools/)   |
| **DBeaver** (optional) | Database client for PostgreSQL | [Install DBeaver](https://dbeaver.io/download/)              |

### Verify Installation

```bash
docker --version
minikube version
kubectl version --client
```

---

## Quick Start

### Step 1: Start Minikube

```bash
minikube start
```

### Step 2: Deploy the Application

Navigate to the `FlashX.Api` directory and run the deployment script:

```bash
cd FlashX.Api
./deploy-minikube.sh
```

This script will:

- Configure Docker to use Minikube's daemon
- Build the API and Worker Docker images
- Deploy PostgreSQL, RabbitMQ, API, and Worker to Kubernetes
- Wait for all services to be ready

### Step 3: Port Forward Services

To access the application from your browser and connect to databases:

```bash
./scripts/port-forward-all.sh
```

This will expose:
| Service | Local URL |
|---------|-----------|
| **API (Swagger UI)** | http://localhost:5007 |
| **PostgreSQL** | localhost:5432 |
| **RabbitMQ Management** | http://localhost:15672 |

### Step 4: Initialize Database Schema

The database is created automatically, but you need to verify the schema exists.

**Option A: Check via terminal**

```bash
kubectl exec -it $(kubectl get pod -l app=postgres -n flashx -o jsonpath='{.items[0].metadata.name}') -n flashx -- psql -U flashx -d flashx -c "\dn"
```

**Option B: Connect via DBeaver**

1. Open DBeaver
2. Create a new PostgreSQL connection:
   - **Host:** `localhost`
   - **Port:** `5432`
   - **Database:** `flashx`
   - **Username:** `flashx`
   - **Password:** `flashx123`
3. Verify schemas exist: `shops`, `products`, `campaigns`

If schemas are missing, run the SQL script manually:

```bash
# Copy and execute Tables.sql
kubectl cp database/Tables.sql flashx/$(kubectl get pod -l app=postgres -n flashx -o jsonpath='{.items[0].metadata.name}'):/tmp/Tables.sql

kubectl exec -it $(kubectl get pod -l app=postgres -n flashx -o jsonpath='{.items[0].metadata.name}') -n flashx -- psql -U flashx -d flashx -f /tmp/Tables.sql
```

---

## Accessing the Application

| Service                 | URL                    | Credentials            |
| ----------------------- | ---------------------- | ---------------------- |
| **Swagger UI**          | http://localhost:5007  | -                      |
| **RabbitMQ Management** | http://localhost:15672 | `flashx` / `flashx123` |
| **PostgreSQL**          | localhost:5432         | `flashx` / `flashx123` |

---

## Useful Commands

| Action                 | Command                                                      |
| ---------------------- | ------------------------------------------------------------ |
| View all pods          | `kubectl get pods -n flashx`                                 |
| View API logs          | `kubectl logs -f -l app=flashx-api -n flashx`                |
| View Worker logs       | `kubectl logs -f -l app=flashx-worker -n flashx`             |
| Minikube Dashboard     | `minikube dashboard`                                         |
| Restart API            | `kubectl rollout restart deployment/flashx-api -n flashx`    |
| Restart Worker         | `kubectl rollout restart deployment/flashx-worker -n flashx` |
| Stop all port-forwards | `Ctrl+C` in the terminal running port-forward-all.sh         |

---

## Troubleshooting

### Pods not starting?

```bash
kubectl describe pod <pod-name> -n flashx
```

### Database schema missing?

Run the Tables.sql script manually (see Step 4 above).

### New code changes not reflected?

```bash
eval $(minikube docker-env)
docker build --no-cache -f api/Dockerfile -t flashx-api:latest ./api
kubectl delete pod -l app=flashx-api -n flashx
```

### Clean restart?

```bash
kubectl delete namespace flashx
./deploy-minikube.sh
```

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                      Minikube Cluster                       │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────────┐  │
│  │  FlashX API │  │   Worker    │  │     PostgreSQL      │  │
│  │   (HTTP)    │  │  (Consumer) │  │     (Database)      │  │
│  └──────┬──────┘  └──────┬──────┘  └──────────┬──────────┘  │
│         │                │                    │             │
│         └────────┬───────┴────────────────────┘             │
│                  │                                          │
│           ┌──────┴──────┐                                   │
│           │  RabbitMQ   │                                   │
│           │   (Queue)   │                                   │
│           └─────────────┘                                   │
└─────────────────────────────────────────────────────────────┘
```

**Flow:**

1. API receives campaign requests → publishes to RabbitMQ
2. Worker consumes messages from RabbitMQ
3. Worker processes campaigns (applies discounts to products)
4. All data is stored in PostgreSQL

**Please feel free to reachout at mamunaiub@hotmail.com**
