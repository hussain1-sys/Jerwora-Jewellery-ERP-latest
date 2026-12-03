\# Backend Code Samples — Jerwora Jewellery ERP



\## Overview



Selected C# source code samples from Jerwora Jewellery ERP, demonstrating backend development with ASP.NET Core, Entity Framework Core, and SQL Server-oriented business applications.



\## Technologies and Concepts



\- C# / ASP.NET Core Web API

\- Entity Framework Core

\- Repository Pattern

\- Dependency Injection

\- LINQ Queries

\- Asynchronous Programming (`async` / `await`)

\- RESTful API Design

\- Entity Mapping with Data Annotations



\## Included Source Files



| File | Description |

|---|---|

| `JewelleryKaratController.cs` | REST API endpoints for retrieving jewellery karat information. |

| `IJewelleryKaratRepository.cs` | Repository abstraction defining asynchronous data retrieval methods. |

| `JewelleryKaratRepository.cs` | Entity Framework Core repository implementation using LINQ and no-tracking queries. |

| `JewelleryKarat.cs` | Entity model defining jewellery karat attributes and database column mappings. |



\## Architecture



API Request → Controller → Repository Interface → Repository Implementation → Entity Framework Core → Database



\## API Endpoints



\*\*GET\*\* `/api/v1/jewellery/karats`



Retrieves the available jewellery karat records.



\*\*GET\*\* `/api/v1/jewellery/karats/{karatId}`



Retrieves a jewellery karat record by its identifier.



\## Important Note



These files are selected source code samples for technical portfolio review. They are not intended to compile or run independently without the remaining application dependencies and configuration.

