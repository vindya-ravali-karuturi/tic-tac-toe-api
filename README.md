# Tic Tac Toe API

## API Configuration

In the `appsettings.json` file, make sure to configure the following values for your API to run correctly:


### Default port
The default port where the API will be hosted is set to 7000. This can be adjusted as needed.

```json
  "Kestrel": {
    "EndPoints": {
        "Http": {
        "Url": "https://*:7000/"
        }
    }
  }
```

### Database Connection String
To connect to your local database, provide the appropriate connection string in the ConnectionStrings section.

```json
 "ConnectionStrings": {
    "Entities": "Server=tcp:localhost,1433;Initial Catalog=tic-tac-toe-api;Persist Security Info=False;User ID={user};Password={password};MultipleActiveResultSets=False;Connection Timeout=30;TrustServerCertificate=true;"
  }
```

### Allowed origins
The AllowedOrigins section defines which domains are allowed to make requests to the API. Update this with your UI URL (e.g., http://localhost:4000).

```json
  "AllowedOrigins": [
    "http://localhost:4000"
  ],
```

### JWT Secret Key
A 32/64-bit key is required for the JWT settings. This key should be securely generated and placed in the JwtSettings.Key section.

```json
  "JwtSettings": {
    "Key": "tic-tac-toe-secret-key",
  }
```


