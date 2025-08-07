# The Gadget Hub - Code Structure

## Overview
The Gadget Hub is an e-commerce platform that sells gadgets without maintaining inventory, sourcing products from distributors (TechWorld, ElectroCom, Gadget Central). The system automates order fulfillment by requesting quotations, comparing responses, placing orders, and notifying customers. Built using a Service-Oriented Architecture (SOA) with .NET Core, the project includes independent services, an ASP.NET Core MVC client application, and supporting infrastructure (RabbitMQ, Ocelot API Gateway). This document outlines the code structure to facilitate understanding, development, and maintenance.

## Project Structure
The repository is organized into directories for each service, the client application,Admin application and distributor application shared libraries, tests, and deployment configurations. Below is the detailed 

## Key Components

Services: Each service (Order, Quotation, etc.) is a standalone .NET Core Web API project with a clear separation of concerns (Controllers, Models, Repositories, Services). They follow RESTful conventions and use dependency injection for maintainability.
ClientWebApp: An ASP.NET Core MVC application for customer and admin interfaces, consuming APIs via the API Gateway.
DistributorWebApp: An ASP.NET Desktop application
Shared: Contains common models and interfaces to reduce code duplication and ensure consistency across services.


## Setup Instructions
Clone the Repository: git clone https://github.com/your-username/the-gadget-hub.git







