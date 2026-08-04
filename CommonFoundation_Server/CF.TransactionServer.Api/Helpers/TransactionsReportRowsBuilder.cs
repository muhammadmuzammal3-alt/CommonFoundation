using CF.TransactionServer.Api.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace CF.TransactionServer.Api.Helpers
{
    /// <summary>
    /// TransactionsReportRowsBuilder
    /// </summary>
    public class TransactionsReportRowsBuilder
    {
        private readonly TransactionsReportRowModel _grandTotalRow;
        private readonly List<TransactionsReportRowModel> _list;

        /// <summary>
        /// Rows
        /// </summary>
        public List<TransactionsReportRowModel> Rows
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
        public TransactionsReportRowsBuilder()
        {
            _list = new List<TransactionsReportRowModel>();
            _grandTotalRow = new TransactionsReportRowModel
            {
                RowType = BaseReportRowModel.GetGrandTotalRowType(),
            };
            _list.Add(_grandTotalRow);
        }

        internal void AddData(TransactionsReportRowModel row)
        {
            AddRowDataAtIndex(0, row);
            AddSubTotalRow(row);
            AddDataRow(row);
        }

        private void AddDataRow(TransactionsReportRowModel row)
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

        private void AddSubTotalRow(TransactionsReportRowModel row)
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

        private void AddRowDataAtIndex(int index, TransactionsReportRowModel row)
        {
            var targetRow = _list[index];
            targetRow.PrepaidTransactions += row.PrepaidTransactions;
            targetRow.PaymentTransactions += row.PaymentTransactions;
            targetRow.CashTransactions += row.CashTransactions;
            targetRow.CardTransactions += row.CardTransactions;
            targetRow.CollectedByCash += row.CollectedByCash;
            targetRow.CollectedByCard += row.CollectedByCard;
        }
    }
}
