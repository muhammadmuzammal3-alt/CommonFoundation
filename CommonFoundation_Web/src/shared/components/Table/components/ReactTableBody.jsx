import React from "react";
import { connect } from "react-redux";
import { systemActions } from "../../../../redux/actions";

const ReactTableBody = ({
  page,
  getTableBodyProps,
  prepareRow,
  setRowData,
  getCellProps,
getTrProps,
}) => (
  <tbody className="table table--bordered" {...getTableBodyProps()}>
    {page.map((row) => {
      prepareRow(row);
      return (
        <tr
          {...row.getRowProps([getTrProps(row)])}
          onDoubleClick={() => {
            setRowData(row.original);
          }}
          className={row.isSelected ? "row-selection" : ""}
        >
          {row.cells.map((cell) => {
            return (
              <td
              // eslint-disable-next-line
                className={`wordbreak-audit ${row.original.isActive == false ? 'text-danger' : ''}`}
                // Return an array of prop objects and react-table will merge them appropriately
                {...cell.getCellProps([
                  {
                    className: cell.column.className,
                    style: cell.column.style,
                  },

                  getCellProps(cell),
                ])}
              >
                {cell.render("Cell")}
              </td>
            );
          })}
        </tr>
      );
    })}
  </tbody>
);

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
});

// mapping action and store the function via props
export default connect(null, mapDispatchToProps)(ReactTableBody);
