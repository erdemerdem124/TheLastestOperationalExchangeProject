using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Hosting;
using System.Text.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System;
using ArbitrageSignalR.Models;
using Finrix.Common.Definitions.Finance;

namespace ArbitrageSignalR.Hubs
{
	public class AppHub : Hub
	{
		private readonly IWebHostEnvironment _env;

		public AppHub(IWebHostEnvironment env)
		{
			_env = env;
		}

		public override async Task OnConnectedAsync()
		{
			await base.OnConnectedAsync();
			Console.WriteLine($"[AppHub] Client connected: {Context.ConnectionId}");

			// Former ArbitrageHub behavior
			await SendInitialArbitrageUpdates();
		}

		public override async Task OnDisconnectedAsync(Exception? exception)
		{
			Console.WriteLine($"[AppHub] Client disconnected: {Context.ConnectionId}");
			await base.OnDisconnectedAsync(exception);
		}

		// --- Arbitrage Transactions (from ArbitrageHub) ---
		public async Task SendInitialArbitrageUpdates()
		{
			var filePath = Path.Combine(_env.ContentRootPath, "mockdata", "arbitrage-transaction.json");

			try
			{
				if (!File.Exists(filePath))
				{
					await Clients.Caller.SendAsync("Error", "Veri dosyası bulunamadı.");
					return;
				}

				var json = await File.ReadAllTextAsync(filePath);
				var data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ArbitrageDTO>>(json);

				if (data == null || data.Count == 0)
				{
					await Clients.Caller.SendAsync("Error", "Veri bulunamadı.");
					return;
				}

				await Clients.Caller.SendAsync("ArbitrageTransactionUpdated", data);
			}
			catch (Exception ex)
			{
				await Clients.Caller.SendAsync("Error", $"Veri okunurken hata oluştu: {ex.Message}");
			}
		}

		// --- Arbitrage Opportunities ---
	public async Task GetArbitrageOpportunities()
        {
            var filePath = Path.Combine(_env.ContentRootPath, "mockdata", "arbitrage-opportunities.json");

            if (!File.Exists(filePath))
            {
                await Clients.Caller.SendAsync("ReceiveArbitrageData", new List<ArbitrageOpportunityDTO>());
                return;
            }

            var jsonString = await File.ReadAllTextAsync(filePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                var jsonData = System.Text.Json.JsonSerializer.Deserialize<List<ArbitrageOpportunityDTO>>(jsonString, options);
                await Clients.Caller.SendAsync("ReceiveArbitrageData", jsonData ?? new List<ArbitrageOpportunityDTO>());
            }
            catch (JsonException)
            {
                await Clients.Caller.SendAsync("ReceiveArbitrageData", new List<ArbitrageOpportunityDTO>());
            }
        }

		// --- Arbitrage Summary (from ArbitrageSummaryHub) ---
		public async Task GetArbitrageSummary(string dateType)
		{
			var filePath = Path.Combine(_env.ContentRootPath, "mockdata", "arbitrage-data.json");

			if (!File.Exists(filePath))
			{
				await Clients.Caller.SendAsync("ReceiveArbitrageData", new List<ArbitrageSummaryDTO>());
				return;
			}

			var jsonString = await File.ReadAllTextAsync(filePath);
			var options = new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase
			};

			try
			{
				var jsonData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, List<ArbitrageSummaryDTO>>>(jsonString, options);

				if (jsonData != null && jsonData.ContainsKey(dateType))
				{
					var dataForDate = jsonData[dateType];
					await Clients.Caller.SendAsync("ReceiveArbitrageData", dataForDate);
				}
				else
				{
					await Clients.Caller.SendAsync("ReceiveArbitrageData", new List<ArbitrageSummaryDTO>());
				}
			}
			catch (System.Text.Json.JsonException)
			{
				await Clients.Caller.SendAsync("ReceiveArbitrageData", new List<ArbitrageSummaryDTO>());
			}
		}

		// --- Assets (from AssetHub) ---
		public async Task GetAssetData()
		{
			var filePath = Path.Combine(_env.ContentRootPath, "mockdata", "crypto-assets.json");

			if (!File.Exists(filePath))
			{
				await Clients.Caller.SendAsync("ReceiveAssetData", new List<AssetDTO>());
				return;
			}

			var jsonString = await File.ReadAllTextAsync(filePath);
			var options = new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase
			};

			try
			{
				var jsonData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, List<AssetDTO>>>(jsonString, options);
				if (jsonData != null && jsonData.ContainsKey("live"))
				{
					var dataForDate = jsonData["live"];
					await Clients.Caller.SendAsync("ReceiveAssetData", dataForDate);
				}
				else
				{
					await Clients.Caller.SendAsync("ReceiveAssetData", new List<AssetDTO>());
				}
			}
			catch (System.Text.Json.JsonException)
			{
				await Clients.Caller.SendAsync("ReceiveAssetData", new List<AssetDTO>());
			}
		}

		// --- Robot Configuration ---
		public async Task GetRobotConfigurations()
		{
			var filePathPrimary = Path.Combine(_env.ContentRootPath, "mockdata", "robot-configurations.json");
			var filePathFallback = Path.Combine(AppContext.BaseDirectory, "mockdata", "robot-configurations.json");
			var pathToUse = File.Exists(filePathPrimary) ? filePathPrimary : filePathFallback;

			Console.WriteLine($"[AppHub] GetRobotConfigurations - primary: {filePathPrimary}, exists={File.Exists(filePathPrimary)}");
			Console.WriteLine($"[AppHub] GetRobotConfigurations - fallback: {filePathFallback}, exists={File.Exists(filePathFallback)}");

			if (!File.Exists(pathToUse))
			{
				Console.WriteLine("[AppHub] robot-configurations.json not found in both locations.");
				await Clients.Caller.SendAsync("ReceiveRobotConfiguration", Array.Empty<RobotConfigurationDTO>());
				return;
			}

			try
			{
				var jsonString = await File.ReadAllTextAsync(pathToUse);
				var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
				var configs = System.Text.Json.JsonSerializer.Deserialize<List<RobotConfigurationDTO>>(jsonString, options) ?? new List<RobotConfigurationDTO>();
				Console.WriteLine($"[AppHub] GetRobotConfigurations - parsed {configs.Count} items from {pathToUse}");
				await Clients.Caller.SendAsync("ReceiveRobotConfiguration", configs);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[AppHub] GetRobotConfigurations error: {ex.Message}");
				await Clients.Caller.SendAsync("ReceiveRobotConfiguration", Array.Empty<RobotConfigurationDTO>());
			}
		}

		// --- Balance ---
		public async Task GetBalanceData()
		{
			var filePath = Path.Combine(_env.ContentRootPath, "mockdata", "balance-data.json");

			if (!File.Exists(filePath))
			{
				await Clients.Caller.SendAsync("ReceiveBalanceData", new List<BalanceDTO>());
				return;
			}

			try
			{
				var jsonString = await File.ReadAllTextAsync(filePath);
				var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
				var balances = System.Text.Json.JsonSerializer.Deserialize<List<BalanceDTO>>(jsonString, options) ?? new List<BalanceDTO>();
				await Clients.Caller.SendAsync("ReceiveBalanceData", balances);
			}
			catch (Exception)
			{
				await Clients.Caller.SendAsync("ReceiveBalanceData", new List<BalanceDTO>());
			}
		}

		// --- Client messaging (removed Hello World broadcast) ---

		public async Task NotifyTableChange(string tableName, string changeType, object data, string senderId)
		{
			Console.WriteLine($"[AppHub] Table change: {tableName} - {changeType} - Client: {senderId}");
			await Clients.All.SendAsync("TableChanged", tableName, changeType, data, senderId, DateTime.Now);
		}

		// --- Robot Configuration Save ---
		public async Task SaveRobotConfiguration(object data)
		{
			Console.WriteLine($"[AppHub] RobotConfiguration saved: {System.Text.Json.JsonSerializer.Serialize(data)}");
			await Clients.All.SendAsync("RobotConfigurationUpdated", data, DateTime.Now);
		}

		public async Task SaveRobotConfigurations(object[] data)
		{
			Console.WriteLine($"[AppHub] RobotConfiguration batch saved: {data?.Length} items");
			await Clients.All.SendAsync("RobotConfigurationBatchUpdated", data, DateTime.Now);
		}

		// --- Exchange / Manual Order ---
		public async Task CreateManualOrder(object manualOrder)
		{
			Console.WriteLine($"[AppHub] ManualOrder received: {System.Text.Json.JsonSerializer.Serialize(manualOrder)}");
			await Clients.All.SendAsync("TableChanged", "ManualOrder", "Create", manualOrder, "AppHub", DateTime.Now);
		}

		// --- Trading Fee Costs ---
		public async Task UpdateTradingFeeCosts(object data)
		{
			Console.WriteLine($"[AppHub] TradingFeeCosts updated: {System.Text.Json.JsonSerializer.Serialize(data)}");
			await Clients.All.SendAsync("TableChanged", "TradingFeeCosts", "Update", data, "AppHub", DateTime.Now);
		}

		public async Task GetManualOrderConfig()
		{
			var filePathPrimary = Path.Combine(_env.ContentRootPath, "mockdata", "manual-order.json");
			if (!File.Exists(filePathPrimary))
			{
				await Clients.Caller.SendAsync("ManualOrderConfig", new { });
				return;
			}
			try
			{
				var jsonString = await File.ReadAllTextAsync(filePathPrimary);
				await Clients.Caller.SendAsync("ManualOrderConfig", jsonString);
			}
			catch (Exception ex)
			{
				await Clients.Caller.SendAsync("ManualOrderConfig", new { error = ex.Message });
			}
		}
	}
}


