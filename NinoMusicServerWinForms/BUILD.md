# NinoMusicServer - Guia de Compilação

## Requisitos

- Visual Studio 2022 ou superior
- .NET 8.0 SDK
- Windows 10 ou superior

## Como Compilar e Executar

### Opção 1: Usando Visual Studio

1. Abra o arquivo `NinoMusicServerWinForms.sln` no Visual Studio
2. Pressione F5 para compilar e executar em modo Debug
3. Ou pressione Ctrl+Shift+B para apenas compilar

### Opção 2: Usando linha de comando

```bash
# Navegar até o diretório do projeto
cd NinoMusicServerWinForms

# Restaurar pacotes NuGet
dotnet restore

# Compilar o projeto
dotnet build

# Executar o projeto
dotnet run
```

### Opção 3: Publicar executável standalone

```bash
# Publicar para Windows x64
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# O executável estará em:
# bin/Release/net8.0-windows/win-x64/publish/NinoMusicServer.exe
```

## Estrutura do Projeto

```
NinoMusicServerWinForms/
├── Models/              # Modelos de dados
│   ├── Music.cs
│   ├── Album.cs
│   ├── Artist.cs
│   ├── ServerInfo.cs
│   └── ServerLog.cs
├── ViewModels/          # Lógica de negócio
│   ├── ServerViewModel.cs
│   ├── MusicsViewModel.cs
│   ├── AlbumsViewModel.cs
│   ├── ArtistsViewModel.cs
│   ├── LibraryViewModel.cs
│   └── MusicPlayerViewModel.cs
├── Views/               # Interface do usuário
│   ├── MainForm.cs
│   ├── LibraryControl.cs
│   ├── MusicsControl.cs
│   ├── AlbumsControl.cs
│   ├── ArtistsControl.cs
│   └── ServerControl.cs
├── Utils/               # Utilitários
│   ├── DbConstants.cs
│   ├── Id3TagUtils.cs
│   └── StringExtensions.cs
└── Program.cs           # Ponto de entrada
```

## Dependências (NuGet)

- **Microsoft.Data.Sqlite** (8.0.0) - Banco de dados SQLite
- **TagLibSharp** (2.3.0) - Leitura/escrita de tags ID3
- **NAudio** (2.2.1) - Reprodução de áudio
- **Newtonsoft.Json** (13.0.3) - Serialização JSON
- **EmbedIO** (3.5.2) - Servidor HTTP embutido

## Funcionalidades

1. **Biblioteca** - Escanear diretórios e importar músicas
2. **Músicas** - Visualizar, pesquisar e reproduzir músicas
3. **Artistas** - Visualização hierárquica por artistas
4. **Álbuns** - Visualização por álbuns
5. **Servidor** - Servidor HTTP na porta 8080 para streaming

## Comandos do Servidor HTTP

- `http://localhost:8080/playMusic/{id}` - Stream de música
- `http://localhost:8080/listMusic` - Lista todas as músicas (JSON)
- `http://localhost:8080/getCover/{id}` - Capa do álbum (JPEG)
- `http://localhost:8080/getLyric/{id}` - Letra da música (texto)
- `http://localhost:8080/serverInfo` - Informações do servidor (JSON)

## Banco de Dados

O banco de dados SQLite é criado automaticamente em:
`%APPDATA%\NinoMusicServer\musicserver.db`

## Troubleshooting

### Erro de permissão no firewall
- Libere a porta 8080 no Windows Firewall
- Execute o Visual Studio como Administrador

### Erro ao ler tags ID3
- Certifique-se que os arquivos MP3/M4A não estão corrompidos
- Verifique se você tem permissões de leitura nos arquivos

### Erro ao reproduzir música
- Instale os codecs de áudio necessários no Windows
- Verifique se o arquivo de áudio existe e está acessível
