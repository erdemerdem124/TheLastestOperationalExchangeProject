using System;
using System.Collections.Generic;
using AutoMapper;
using ArbitrageSignalR.Models;
using FinrixModels = Finrix.Common.Definitions.Finance;

namespace ArbitrageSignalR.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			// Asset
			CreateMap<FinrixModels.Asset, AssetDTO>()
				.ForMember(d => d.Blockchain, opt => opt.MapFrom(s => s.Blockchain))
				.ForMember(d => d.BlockchainAddress, opt => opt.MapFrom(s => s.BlockchainAddress))
				.ForMember(d => d.AssetType, opt => opt.MapFrom(s => s.AssetType.HasValue ? s.AssetType.Value.ToString() : null))
				.ForMember(d => d.Leverage, opt => opt.MapFrom(s => s.Leverage.HasValue ? (int?)Convert.ToInt32(s.Leverage.Value) : null))
				.ForMember(d => d.DisplayDecimals, opt => opt.MapFrom(s => s.DisplayDecimals ?? 0));

			CreateMap<AssetDTO, FinrixModels.Asset>()
				.ForMember(d => d.AssetType, opt => opt.Ignore())
				.ForMember(d => d.Leverage, opt => opt.MapFrom(s => s.Leverage.HasValue ? (decimal?)s.Leverage.Value : null))
				.ForMember(d => d.DisplayDecimals, opt => opt.MapFrom(s => (int?)s.DisplayDecimals));

			// Order
			CreateMap<FinrixModels.Order, OrderDTO>()
				.ForMember(d => d.Price, opt => opt.MapFrom(s => (double)s.Price))
				.ForMember(d => d.Lot, opt => opt.MapFrom(s => (double)s.Amount));

			CreateMap<OrderDTO, FinrixModels.Order>()
				.ForMember(d => d.Price, opt => opt.MapFrom(s => (decimal)s.Price))
				.ForMember(d => d.Amount, opt => opt.MapFrom(s => (decimal)s.Lot));

			// TradingPath (DTO has only Name)
			CreateMap<FinrixModels.TradingPath, TradingPathDTO>()
				.ForMember(d => d.Name, opt => opt.MapFrom(s => s.FriendlyName));
			CreateMap<TradingPathDTO, FinrixModels.TradingPath>()
				.ForMember(d => d.FriendlyName, opt => opt.MapFrom(s => s.Name));

			// Arbitrage (basic fields)
			CreateMap<FinrixModels.Arbitrage, ArbitrageDTO>()
				.ForMember(d => d.DateAdded, opt => opt.MapFrom(s => s.DateAdded.ToString()))
				.ForMember(d => d.TradingPath, opt => opt.MapFrom(s => s.TradingPath))
				.ForMember(d => d.Orders, opt => opt.MapFrom(s => s.Orders));
			CreateMap<ArbitrageDTO, FinrixModels.Arbitrage>()
				.ForMember(d => d.TradingPath, opt => opt.MapFrom(s => s.TradingPath))
				.ForMember(d => d.Orders, opt => opt.MapFrom(s => s.Orders));

			// ArbitrageOpportunity (approximate mapping)
			CreateMap<FinrixModels.ArbitrageOpportunity, ArbitrageOpportunityDTO>()
				.ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
				.ForMember(d => d.TradingPath, opt => opt.MapFrom(s => s.Path != null ? s.Path.FriendlyName : null))
				.ForMember(d => d.UsdVolume, opt => opt.MapFrom(s => s.UsdVolume != null ? (double)s.UsdVolume.Amount : 0))
				.ForMember(d => d.CoinVolume, opt => opt.MapFrom(s => s.CoinVolume != null ? (double)s.CoinVolume.Amount : 0))
				.ForMember(d => d.ExpectedReturnRatio, opt => opt.MapFrom(s => (double)s.ExpectedReturnRatio))
				.ForMember(d => d.TimestampUs, opt => opt.MapFrom(s => (long)s.Timestamp))
				.ForMember(d => d.LifeSpan, opt => opt.MapFrom(s => s.LifeSpan))
				.ForMember(d => d.DateAdded, opt => opt.MapFrom(s => s.DateAdded))
				.ForMember(d => d.PriceLevels, opt => opt.MapFrom(s => s.Prices != null ? new List<double>(s.Prices.ConvertAll(p => (double)p)) : new List<double>()))
				.ForMember(d => d.LimitProfitablePrices, opt => opt.MapFrom(s => s.LimitProfitablePrices != null ? new List<double>(s.LimitProfitablePrices.ConvertAll(p => (double)p)) : new List<double>()));

			CreateMap<ArbitrageOpportunityDTO, FinrixModels.ArbitrageOpportunity>()
				.ForMember(d => d.Path, opt => opt.Ignore())
				.ForMember(d => d.UsdVolume, opt => opt.Ignore())
				.ForMember(d => d.CoinVolume, opt => opt.Ignore())
				.ForMember(d => d.StartingVolume, opt => opt.Ignore())
				.ForMember(d => d.Prices, opt => opt.Ignore())
				.ForMember(d => d.LimitProfitablePrices, opt => opt.Ignore());

			// RobotConfiguration
			CreateMap<FinrixModels.RobotConfiguration, RobotConfigurationDTO>()
				.ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
				.ForMember(d => d.Type, opt => opt.MapFrom(s => s.GeneralRobotConfigurationType.ToString()))
				.ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name))
				.ForMember(d => d.UserFriendlyName, opt => opt.MapFrom(s => s.UserFriendlyName))
				.ForMember(d => d.CustomerFriendlyName, opt => opt.MapFrom(s => s.CustomerFriendlyName))
				.ForMember(d => d.CssClass, opt => opt.MapFrom(s => s.CssClass))
				.ForMember(d => d.EditorType, opt => opt.MapFrom(s => s.EditorType.ToString()))
				.ForMember(d => d.Unit, opt => opt.MapFrom(s => s.Unit))
				.ForMember(d => d.DisplayDecimals, opt => opt.MapFrom(s => s.DigitCount))
				.ForMember(d => d.EditorChangeStep, opt => opt.MapFrom(s => (double)s.EditorChangeStep))
				.ForMember(d => d.IsVisible, opt => opt.MapFrom(s => s.IsVisible))
				.ForMember(d => d.DateAdded, opt => opt.MapFrom(s => (DateTime?)s.DateAdded));

			CreateMap<RobotConfigurationDTO, FinrixModels.RobotConfiguration>()
				.ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name))
				.ForMember(d => d.UserFriendlyName, opt => opt.MapFrom(s => s.UserFriendlyName))
				.ForMember(d => d.CustomerFriendlyName, opt => opt.MapFrom(s => s.CustomerFriendlyName))
				.ForMember(d => d.CssClass, opt => opt.MapFrom(s => s.CssClass))
				.ForMember(d => d.DigitCount, opt => opt.MapFrom(s => s.DisplayDecimals))
				.ForMember(d => d.EditorChangeStep, opt => opt.MapFrom(s => (decimal)(s.EditorChangeStep)))
				.ForMember(d => d.IsVisible, opt => opt.MapFrom(s => s.IsVisible))
				.ForMember(d => d.Type, opt => opt.Ignore())
				.AfterMap((src, dest) =>
				{
					if (!string.IsNullOrWhiteSpace(src.Type) &&
						Enum.TryParse<Finrix.Common.Definitions.Finance.Enums.GeneralRobotConfigurationType>(src.Type, true, out var gen))
					{
						dest.GeneralRobotConfigurationType = gen;
					}
					if (!string.IsNullOrWhiteSpace(src.EditorType) &&
						Enum.TryParse<Finrix.Common.Definitions.Finance.Enums.WebValueEditorType>(src.EditorType, true, out var editor))
					{
						dest.EditorType = editor;
					}
				});

			// Balance and entries
			CreateMap<FinrixModels.Balance, BalanceDTO>()
				.ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
				.ForMember(d => d.DateAdded, opt => opt.MapFrom(s => s.DateAdded))
				.ForMember(d => d.Exchange, opt => opt.Ignore())
				.ForMember(d => d.Blockchain, opt => opt.Ignore())
				.ForMember(d => d.Entries, opt => opt.MapFrom(s => ToEntries(s)));

			CreateMap<BalanceDTO, FinrixModels.Balance>()
				.ConstructUsing(s => new FinrixModels.Balance())
				.AfterMap((src, dest, ctx) =>
				{
					dest.Id = src.Id;
					dest.DateAdded = src.DateAdded;
					if (src.Entries != null)
					{
						foreach (var e in src.Entries)
						{
							var asset = ctx.Mapper.Map<FinrixModels.Asset>(e.Currency);
							dest[asset] = new FinrixModels.BalanceEntity
							{
								Available = new FinrixModels.Capital(asset, (decimal)e.Available),
								Total = new FinrixModels.Capital(asset, (decimal)e.Total)
							};
						}
					}
				})
				;
		}

		private static List<BalanceEntryDTO> ToEntries(FinrixModels.Balance balance)
		{
			var result = new List<BalanceEntryDTO>();
			foreach (var kvp in balance)
			{
				var asset = kvp.Key;
				var entity = kvp.Value;
				result.Add(new BalanceEntryDTO
				{
					Currency = new AssetDTO
					{
						Id = asset.Id,
						Name = asset.Name,
						Blockchain = asset.Blockchain,
						BlockchainAddress = asset.BlockchainAddress,
						DisplayDecimals = asset.DisplayDecimals ?? 0
					},
					Available = (double)(entity.Available?.Amount ?? 0),
					Total = (double)(entity.Total?.Amount ?? 0)
				});
			}
			return result;
		}
	}
}


