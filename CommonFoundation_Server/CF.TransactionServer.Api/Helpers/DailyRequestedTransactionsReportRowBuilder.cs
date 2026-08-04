using CF.TransactionServer.Api.Models;
using System.Collections.Generic;

namespace CF.TransactionServer.Api.Helpers
{
    /// <summary>
    /// DailyRequestedTransactionsReportRowBuilder
    /// </summary>
    public class DailyRequestedTransactionsReportRowBuilder
    {
        private readonly DailyRequestedTransactionsReportRowModel _grandTotalRow;
        private readonly List<DailyRequestedTransactionsReportRowModel> _list;

        /// <summary>
        /// Rows
        /// </summary>
        public List<DailyRequestedTransactionsReportRowModel> Rows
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
        public DailyRequestedTransactionsReportRowBuilder()
        {
            _list = new List<DailyRequestedTransactionsReportRowModel>();
            _grandTotalRow = new DailyRequestedTransactionsReportRowModel
            {
                RowType = BaseReportRowModel.GetGrandTotalRowType(),
            };
            _list.Add(_grandTotalRow);
        }

        internal void AddData(DailyRequestedTransactionsReportRowModel row)
        {
            AddRowDataAtIndex(0, row);
            AddSubTotalRow(row);
            AddDataRow(row);
        }

        private void AddDataRow(DailyRequestedTransactionsReportRowModel row)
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

        private void AddSubTotalRow(DailyRequestedTransactionsReportRowModel row)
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

        private void AddRowDataAtIndex(int index, DailyRequestedTransactionsReportRowModel row)
        {
            var targetRow = _list[index];
            targetRow.NotProcessed += row.NotProcessed;
            targetRow.InProcess += row.InProcess;
            targetRow.CanceledByUser += row.CanceledByUser;
            targetRow.CanceledByTimeout += row.CanceledByTimeout;
            targetRow.WaitForDelivery += row.WaitForDelivery;
            targetRow.Completed += row.Completed;
            targetRow.Refused += row.Refused;
        }
    }
}
