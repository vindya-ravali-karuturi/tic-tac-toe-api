# Tic Tac Toe API

## CONFIG UPDATE

In `appsettings.json` configure below values accordingly 

- Default port to host the api
- The connection string to your local database
- Allowed origin needs to be updated to UI URL.
- JWT secret key to a 64 bit key as it is standard format. 

```json
{
  "Kestrel": {
    "EndPoints": {
        "Http": {
        "Url": "https://*:7000/"
        }
    }
  },  
  "ConnectionStrings": {
    "Entities": "Server=tcp:localhost,1433;Initial Catalog=tic-tac-toe-api;Persist Security Info=False;User ID={user};Password={password};MultipleActiveResultSets=False;Connection Timeout=30;TrustServerCertificate=true;"
  },
   "AllowedOrigins": [
    "http://localhost:4000"
   ],
  "JwtSettings": {
    "Key": "tic-tac-toe-secret-key",
  }
}
```

