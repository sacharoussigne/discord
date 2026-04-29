# Discord fork (educational)

Fork éducatif type Discord, pour entraînement.

## Prérequis

- **Backend**: .NET (voir `discord.backend/Discord.csproj`)
- **Frontend**: Angular (voir `discord.frontend/`)
- **DB**: MySQL (Pomelo EF Core)

## Lancer en local

### Backend (.NET)

Le backend attend au minimum:

- `ConnectionStrings:DefaultConnection`
- `JwtSettings:SecretKey`

Ne pas mettre de secrets dans `appsettings*.json`. Utilise **User Secrets** (dev) ou des **variables d’environnement**.

Exemple (dev, PowerShell):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=discord;User=root;Password=CHANGE_ME;" --project .\discord.backend
dotnet user-secrets set "JwtSettings:SecretKey" "CHANGE_ME_MIN_32_CHARS" --project .\discord.backend
```

Puis:

```powershell
dotnet run --project .\discord.backend
```

### Frontend (Angular)

```powershell
cd .\discord.frontend
npm install
npm start
```

