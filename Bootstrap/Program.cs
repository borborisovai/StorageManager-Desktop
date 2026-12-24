using StorageManager.Core;
using StorageManager.Services.Config;
using StorageManager.Services.UI;

ApplicationBuilder builder = new();

builder
.AddConfig()
.AddHttpClient()
.AddUI();

Application app = builder.Build();
app.GetUI().StartUI();
