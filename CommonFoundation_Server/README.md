
# UnixFor Common Foundation Backend

## General organization of the project:

The project is divided into the following Source Folders.

 1. **Applications**

    All the applications inside this folder collectively support unixfor platform and serves behind the gateway, more applications can be added.
    
    All the applications communicates with each other through event bus and does not know the existance of gateway (except monitoring api). 

    Following applications are in the system:
	
	i. *Audit*

    Audit api consists of services that reads audit logs form event bus, saves them inside database and show these logs.

	ii. *Auth*

    Auth api is responsible for authentication and authorization.

	iii. *Common Foundation*

    Common foundation api serves configuration of basic entities like hardware, service points, holiday profile & working schedules etc. 

	iv. *Communication*

    Communication api is responsible for sending emails and will be used in future for other kind of communications like Call, SMS etc.

	v. *Monitoring*

    Monitoring api monitors all services including gateway and based on specified rules, sends information to administrators using communication api.

    vi. *Reporting*

    Reporting api is used for dynamic reporting configurations.

    vii. *Total Care*

    Total care api stores information of status of machines running on different service points and provides detailed reporting on their availability. 

    viii. *Transaction Server*

    Transaction server api is responsible for storing and processing transactions coming from different sources and have different static reports to present those transactions to end user.

 2. **Domain**

    It consists of projects that contains domain classes and models that represents each database entities. 
    Each class that represents a database table is postfixed as entity e.g., UserEntity and is placed inside entities folder.

    The domain architecture follows code first approach, so migrations folder exists with all the migrations.

    Also SQL scripts are generated from time to time and added inside solution folders SQL_SCRIPTS folder with version number prefixed, e.g., 001_*, 002_* and so on.

    These scripts should run in the sequence numbered as mention above to build SQL databases.

 3. **Infrastructure**

    Ocelot Gateway & Rabbit MQ Event Bus support libraries are inside infrastructure folder. 

    In order to create audit logs, system follows asynchronous approach using Rabbit MQ Event Bus and thus a producer service enque logs in respective channel.
    
    A consumer service inside audit api read those logs and saves them inside audit log database, and these logs are visible on audit screen inside common foundation.

    This architecure is using ocelot gateway, which handles authentication and authorization on server side.

    Locally Gateway is configured to run on 9000 port.
 
 4. **Shared**

    This section contains the following projects which are shared across other applications.

    i. *Asset Manager*

    Asset manager manages assets (images etc) and stores them to cloud or local storage.

    ii. *Communication Core*

    This library is a core component which is used by communication api.

    iii. *Health Checks*

    This library holds customized health checks (like database availability) which are used by different APIs. The provided health check information is used by monitoring service.

    iv. *Shared Models*

    Models, which are used across different APIs are candidates for this library.

    v. *Shared MVC*

    Base MVC controller that represents and returns generic response is shared across api controllers using this library project.

    vi. *Shared Services*

    Different services that are required by more than one API project are created inside shared services.

 5. **Solution Items**

    SQL scripts are generated from time to time and added inside solution folders SQL_SCRIPTS folder with version number prefixed, e.g., 001_*, 002_* and so on.

 6. **Tools**

    Tools folder contains:

    > Password Encryption Tool

    > Report Designer

    > TMA (Terminal Management Agent) Simulated

## Instructions for Running

- Download the latest code from GitHub

- SQL scripts (located inside SQL_SCRIPTS folder) should run in the sequence numbered as mention above to build SQL databases.

    These scripts will create databases for following applications:

    > Common Foundation

    > Common Foundation Audit

    > Transaction Server

    > Total Care

- Run the ocelot service gateway and all microservices by setting multiple startup projects. 

- Login Using following credentials

POST http://localhost:9000/api/v1/login

```
BODY:
{
  "userName": "admin",
  "password": "Admin!23"
}
```

```
RESPONSE:
{
    "status": 0,
    "payload": {
        "user": {
            "screenPriviliges": [],
            "preferences": {
                "locale": "en"
            },
            "id": 3,
            "userName": "admin",
            "isActive": true,
            "userTypeId": 1,
            "organizationId": 2,
            "userGroupId": 1,
            "userGroupName": null,
            "userTypeName": null,
            "organizationName": null
        },
        "token": "token_string_value"
    },
    "message": null,
    "errors": null
}
```

- Use token_string_value as Bearer Token in corresponding api calls for authentication.

- All the other api end points can be viewed / tested through Swagger UI.

## Scaffolding Database Context & Entities from existing Database

To Scaffold entities from existing database following command can be used:

scaffold-dbcontext "Data Source=.\SQLEXPRESS;Initial Catalog={Database_Name};Integrated Security=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Entities -ContextDir Database -Project CF.{Project_Name}.Domain -NoOnConfiguring -Force


