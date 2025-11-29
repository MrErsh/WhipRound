using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Windows.ApplicationModel;
using Windows.ApplicationModel.DataTransfer;
using Template10.Mvvm;
using Template10.Utils;
using WhipRound.Extensions;
using WhipRound.Infrastructure;
using WhipRound.Models;
using WhipRound.Services;
using WhipRound.Views;

namespace WhipRound.ViewModels
{
	//todo: переименовать MainPageViewModel
	public class MainViewModel : ViewModelLocalizedBase
	{
		private readonly CalculationService _calculationService;

		private ObservableCollection<NameValue> _contributions;
		private ObservableCollection<Debt> _debts;

		private decimal _newItemAmount;
		private string _newItemName;
		private bool _amountIsValid;
		private bool _textIsValid;

		public MainViewModel(CalculationService calculationService)
		{
			_calculationService = calculationService;

			_contributions = new ObservableCollection<NameValue>();
			_debts = new ObservableCollection<Debt>();
			AddItemCommand = new DependentDelegateCommand(AddItemAction,
				CanAddItem,
				this,
				() => AmountIsValid,
				() => TextIsValid,
				() => NewItemName);
			RemoveItemCommand = new DelegateCommand<NameValue>(RemoveItemAction);

			// todo: Может хелперы какие сделать для этого
			if (DesignMode.DesignModeEnabled)
			{
				_contributions.AddRange(new[]
				{
					new NameValue {Name = "Человек 1", Value = 124},
					new NameValue {Name = "Человек 2", Value = 116},
					new NameValue {Name = "Человек 3", Value = 280}
				});
				for (var i = 0; i < 120; i++)
					_contributions.Add(new NameValue {Name = "asd", Value = 12m});
				RecalculateDebts();
			}
		}

		public decimal NewItemAmount
		{
			get { return _newItemAmount; }
			set { Set(ref _newItemAmount, value); }
		}

		public string NewItemName
		{
			get { return _newItemName; }
			set
			{
				Set(ref _newItemName, value);
				ValidateNewItemName(value);

			}
		}

		//todo: это нехорошо
		private void ValidateNewItemName(string newItemName)
		{
			TextIsValid = !newItemName.IsNullOrEmpty()
			              && Contributions.All(contrib => contrib.Name != newItemName);
		}

		public bool AmountIsValid
		{
			get { return _amountIsValid; }
			set { Set(ref _amountIsValid, value); }
		}

		public bool TextIsValid
		{
			get { return _textIsValid; }
			private set { Set(ref _textIsValid, value); }
		}

		public DependentDelegateCommand AddItemCommand { get; }

		public DelegateCommand<NameValue> RemoveItemCommand { get; }

		public ObservableCollection<NameValue> Contributions
		{
			get { return _contributions; }
			set
			{
				Set(ref _contributions, value);
				RecalculateDebts();
			}
		}

		public ObservableCollection<Debt> Debts
		{
			get { return _debts; }
			set { Set(ref _debts, value); }
		}

		public void GotoSettings() =>
			NavigationService.Navigate(typeof (SettingsPage), 0);

		public void GotoAbout() =>
			NavigationService.Navigate(typeof (SettingsPage), 1);

		private void AddItemAction()
		{
			Contributions.Insert(0, new NameValue {Name = NewItemName, Value = NewItemAmount});
			
			NewItemAmount = decimal.Zero;
			NewItemName = string.Empty;

			RecalculateDebts();
		}

		private bool CanAddItem()
		{
			return AmountIsValid && TextIsValid;
		}

		private void RemoveItemAction(NameValue contribution)
		{
			var item = Contributions.First(c => c.Name == contribution.Name);
			Contributions.Remove(item);
			RecalculateDebts();
			AddItemCommand.RaiseCanExecuteChanged();
		}

		private void RecalculateDebts()
		{
			var debts = _calculationService.CalculateDebts(_contributions
				.Select(x => new Contribution {Amount = x.Value, Name = x.Name})
				.ToArray());
			Debts = new ObservableCollection<Debt>(debts);
			if (Contributions.Any())
			{
				PerPerson = Contributions.Average(contrib => contrib.Value);
				TotalAmount = Contributions.Sum(contrib => contrib.Value);
			}
			else
			{
				PerPerson = decimal.Zero;
				TotalAmount = decimal.Zero;
			}
		}

		private decimal _perPerson;

		public decimal PerPerson
		{
			get { return _perPerson; }
			set { Set(ref _perPerson, value); }
		}

		private decimal _totalAmount;
		public decimal TotalAmount
		{
			get { return _totalAmount; }
			set { Set(ref _totalAmount, value); }
		}

		public void FillSharedContent(DataRequest request)
		{
			var requestData = request.Data;
			var text = Strings.ResultsNoDebts;
			
			if (Debts.Any())
			{
				var sb = new StringBuilder();
				sb.AppendLine(DateTime.Now.ToString(CultureInfo.CurrentCulture));
				sb.AppendLine($"{Strings.ResultDebtor}\t{Strings.ResultCreditor}\t{Strings.ResultDebt}");

				foreach (var debt in Debts)
				{
					sb.AppendLine($"{debt.From}\t{debt.To}\t{debt.Amount}");
				}
				text = sb.ToString();
			}
			requestData.SetText(text);
			requestData.Properties.Title = "WhipRound: " + DateTime.Now.ToString(CultureInfo.CurrentCulture);
		}
	}
}