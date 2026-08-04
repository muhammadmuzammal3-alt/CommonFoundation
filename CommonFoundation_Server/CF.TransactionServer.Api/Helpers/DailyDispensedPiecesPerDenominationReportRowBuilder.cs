using Amazon.Runtime.Internal.Transform;
using CF.TransactionServer.Api.Models;
using System.Collections.Generic;
using System.Linq;

namespace CF.TransactionServer.Api.Helpers
{
    /// <summary>
    /// CardPaymentTransactionsReportRowBuilder
    /// </summary>
    public class DailyDispensedPiecesPerDenominationReportRowBuilder
    {
        private readonly DailyDispensedPiecesPerDenominationReportRowModel _grandTotalRow;
        private readonly List<DailyDispensedPiecesPerDenominationReportRowModel> _list;


        /// <summary>
        /// Rows
        /// </summary>
        public List<DailyDispensedPiecesPerDenominationReportRowModel> Rows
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
        public DailyDispensedPiecesPerDenominationReportRowBuilder()
        {
            _list = new List<DailyDispensedPiecesPerDenominationReportRowModel>();
            _grandTotalRow = new DailyDispensedPiecesPerDenominationReportRowModel
            {
                RowType = BaseReportRowModel.GetGrandTotalRowType(),
            };
            _list.Add(_grandTotalRow);
        }

        internal void AddData(DailyDispensedPiecesPerDenominationReportRowModel row)
        {
            AddRowDataAtIndex(0, row);
            AddSubTotalRow(row);
            AddDataRow(row);

        }

        private void AddDataRow(DailyDispensedPiecesPerDenominationReportRowModel row)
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

        private void AddSubTotalRow(DailyDispensedPiecesPerDenominationReportRowModel row)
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

        private void AddRowDataAtIndex(int index, DailyDispensedPiecesPerDenominationReportRowModel row)
        {
            var targetRow = _list[index].Clone();

            //Add if key not exist else add to value only
            row.DenominationItems.ToList().ForEach(x =>
            {
                var isExist = targetRow.DenominationItems.ContainsKey(x.Key);

                if (isExist)
                {
                    targetRow.DenominationItems[x.Key] += x.Value;
                }
                else
                {
                    targetRow.DenominationItems.Add( x.Key,  x.Value );
                }
            });

            _list[index] = targetRow;
            
        }
    }
}
