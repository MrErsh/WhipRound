using System;
using System.Collections.Generic;
using System.Linq;
using WhipRound.Models;

namespace WhipRound.Services
{
	//todo: tests
	public class CalculationService
    {
		private const int ResultDecimalPlaces = 2;

		public Debt[] CalculateDebts(Contribution[] contributions)
        {
			if(contributions == null || contributions.Length == 0)
				return new Debt[0];

            var amountPerPerson = contributions.Average(c => c.Amount);

            var sinks = new List<NameValue>();
            var sources = new List<NameValue>();
            var results = new List<Debt>();

            foreach (var contrib in contributions)
            {
                if (contrib.Amount > amountPerPerson)
                {
                    sinks.Add(new NameValue
                    {
                        Name = contrib.Name,
                        Value = contrib.Amount - amountPerPerson
                    });
                }
                else if (contrib.Amount < amountPerPerson)
                {
                    sources.Add(new NameValue
                    {
                        Name = contrib.Name,
                        Value = amountPerPerson - contrib.Amount
                    });
                }
            }

            foreach (var source in sources)
            {
                foreach (var sink in sinks)
                {
                    if (source.Value == 0)
                        break;
                    if (sink.Value == 0)
                        break;
                    if (sink.Value == source.Value)
                    {
                        results.Add(
                            new Debt
                            {
                                From = source.Name,
                                To = sink.Name,
                                Amount = Math.Round(source.Value, ResultDecimalPlaces)
                            });
                        sink.Value = 0;
                        source.Value = 0;
                        break;
                    }
                }
            }

            foreach (var source in sources)
            {
                foreach (var sink in sinks)
                {
                    if (source.Value == 0)
                        break;
                    if (sink.Value == 0)
                        break;

                    var transfer = sink.Value <= source.Value
                        ? sink.Value
                        : source.Value;

                    results.Add(new Debt
                    {
                        From = source.Name,
                        To = sink.Name,
                        Amount = Math.Round(transfer, ResultDecimalPlaces)
                    });
                    sink.Value = sink.Value - transfer;
                    source.Value = source.Value - transfer;
                }
            }
            return results.ToArray();
        }
    }
}