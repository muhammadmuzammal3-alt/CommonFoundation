using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Linq;

namespace CF.TransactionServer.Api.Helpers
{
    /// <summary>
    /// CardPaymentTransactionsReportRowBuilder
    /// </summary>
    public class CardPaymentTransactionsReportRowBuilder
    {
        private readonly CardPaymentTransactionsReportRowModel _grandTotalRow;
        private readonly List<CardPaymentTransactionsReportRowModel> _list;

        /// <summary>
        /// Rows
        /// </summary>
        public List<CardPaymentTransactionsReportRowModel> Rows
        {
            get
            {
                for (int i = 0; i < _list.Count; i++)
                {
                    _list[i].Id = i + 1;
                }
                return _list;
            }
        }

        /// <summary>
        /// TransactionsReportRowsBuilder
        /// </summary>
        public CardPaymentTransactionsReportRowBuilder()
        {
            _list = new List<CardPaymentTransactionsReportRowModel>();
            _grandTotalRow = new CardPaymentTransactionsReportRowModel
            {
                RowType = BaseReportRowModel.GetGrandTotalRowType(),
            };
            _list.Add(_grandTotalRow);
        }

        internal void AddData(CardPaymentTransactionsReportRowModel row)
        {
            AddRowDataAtIndex(0, row);
            AddSubTotalRow(row);
            AddDataRow(row);
        }

        private void AddDataRow(CardPaymentTransactionsReportRowModel row)
        {
            var index = _list.FindIndex(x => x.Network == row.ServicePointCode);
            if (index == -1)
            {
                index = _list.FindLastIndex(x => x.LocationCode == row.LocationCode);
                if (index + 1 == _list.Count)
                    _list.Add(row);
                else
                    _list.Insert(index + 1, row);
            }
            else
            {
                AddRowDataAtIndex(index, row);
            }
        }

        private void AddSubTotalRow(CardPaymentTransactionsReportRowModel row)
        {
            var index = _list.FindIndex(x => x.Network == row.LocationCode);
            if (index == -1)
            {
                var rowCopy = row.Clone();
                rowCopy.RowType = BaseReportRowModel.GetSubTotalRowType();
                _list.Add(rowCopy);
            }
            else
            {
                AddRowDataAtIndex(index, row);
            }
        }

        private void AddRowDataAtIndex(int index, CardPaymentTransactionsReportRowModel row)
        {
            var targetRow = _list[index].Clone();
            targetRow.DeliveredTransactions += row.DeliveredTransactions;
            targetRow.CollectedByCardInTotal += row.CollectedByCardInTotal;

            //Add if key not exist else add to value only
            row.CardValue.ToList().ForEach(x =>
            {
                var isExist = targetRow.CardValue.ContainsKey(x.Key);

                if (isExist)
                {
                    targetRow.CardValue[x.Key] += x.Value;
                }
                else
                {
                    targetRow.CardValue.Add(x.Key, x.Value);
                }
            });

            _list[index] = targetRow;
        }
    }
}
