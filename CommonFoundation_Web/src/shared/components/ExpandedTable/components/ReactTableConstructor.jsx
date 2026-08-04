import React, { useEffect } from "react";
import { connect } from "react-redux";
import {
  useTable,
  usePagination,
  useRowSelect,
  useExpanded,
  useFlexLayout,
} from "react-table";
import { useTranslation } from "react-i18next";
import { systemActions } from "../../../../redux/actions";

let selectedRows = [];

const ReactTableConstructor = (props) => {
  const { t } = useTranslation("common");

  const { tableConfig, tableOptions, getCellProps, getTrProps } = props;

  const { screenConfiguration } = tableConfig;

  const {
    toggleAllRowsSelected,
    toggleAllRowsExpanded,
    isAllRowsSelected,
    getTableProps,
    getTableBodyProps,
    headerGroups,
    rows,
    prepareRow,
    selectedFlatRows,
  } = useTable(
    {
      stateReducer: (newState, action) => {
        if (action.type === "toggleAllRowsSelected" && action.value === false) {
          selectedRows = [];
          props.selectedRows([]);

          return {
            ...newState,
            selectedRowIds: {},
          };
        }
        return newState;
      },
      ...tableOptions,
    },
    useExpanded,
    usePagination,
    useRowSelect,
    useFlexLayout
  );

  useEffect(() => {
    if (props.allSelectedRows.length === 0) selectedRows = [];
    // eslint-disable-next-line
  }, [props.allSelectedRows]);

  // [================Multi Select==================================]
  const addToSelectedRows = (rowOriginal) => {
    const index = selectedRows.findIndex((x) => x.id === rowOriginal.id);
    if (index === -1) {
      selectedRows.push(rowOriginal);
    }
  };

  const removeFromSelectedRows = (rowOriginal) => {
    const index = selectedRows.findIndex((x) => x.id === rowOriginal.id);
    if (index !== -1) {
      selectedRows = selectedRows.filter((x) => x.id !== rowOriginal.id);
    }
  };

  useEffect(() => {
    rows.forEach((row) => {
      removeFromSelectedRows(row.original);
    });

    selectedFlatRows.forEach((row) => {
      addToSelectedRows(row.original);
    });

    //= ================
    if (selectedRows.length > 0) {
      props.showActionDropdown(false);
    } else {
      props.showActionDropdown(true);
    }
    props.selectedRows([...selectedRows]);
    // eslint-disable-next-line
  }, [selectedFlatRows]);

  // [========================]

  // **********************For select Everything****************************
  useEffect(() => {
    // here we are passing the use table function to redux state
    // which helps select all the rows of current page
    props.allRowsCheckBoxToggler(toggleAllRowsSelected);
    // eslint-disable-next-line
  }, []);

  useEffect(() => {
    // we are sending this attribute to the redux state which returns
    // true if all rows are selected
    props.toggleAllSelected(isAllRowsSelected); // IS_SELECT_ALL
    if (!isAllRowsSelected) {
      // if all rows are not selected we turn everything selected
      // flag false stored in redux state
      props.toggleEverythingSelected(false); // EVERYTHING_SELECTED
    }
    // eslint-disable-next-line
  }, [isAllRowsSelected]);

  useEffect(() => {
    if (tableOptions.data.length > 0) {
      toggleAllRowsExpanded(true);
    }
    // eslint-disable-next-line
  }, [tableOptions.data]);

  return (
    <div className="table_background">
      <div className="table react-table table-striped table-hover table--not-pagination overflow-table">
        <table
          {...getTableProps()}
          className={
            screenConfiguration.preview && rows.length
              ? "react-table resizable-table-childWidth"
              : "react-table resizable-tree-table"
          }
        >
          <thead className="thead th">
            {headerGroups.map((headerGroup) => (
              <tr
                {...headerGroup.getHeaderGroupProps()}
                className="react-table thead tr"
              >
                {headerGroup.headers.map((column) => (
                  <th
                    {...column.getHeaderProps()}
                    className="thead tr wordbreak-audit"
                  >
                    <div>
                      <span className="d-flex space-wrap">
                        {typeof column.render("Header") === "string"
                          ? t(column.render("Header"))
                          : column.render("Header")}
                      </span>
                    </div>
                  </th>
                ))}
              </tr>
            ))}
          </thead>

          {rows.length > 0 ? (
            <tbody className="table table--bordered" {...getTableBodyProps()}>
              {rows.map((row) => {
                prepareRow(row);
                return (
                  <tr
                    {...row.getRowProps([getTrProps(row)])}
                    onDoubleClick={() => {
                      props.setRowData(row.original);
                    }}
                    className={row.isSelected ? "row-selection" : ""}
                  >
                    {row.cells.map((cell) => {
                      return (
                        <td
                          className={`wordbreak-audit ${
                            // eslint-disable-next-line
                            row.original.isActive == false ? "text-danger" : ""
                          }`}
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
          ) : (
            <tbody className="table table--bordered">
              <tr className="text-center">
                <td
                  className="text-center d-inline empty-table-row"
                  colSpan="14"
                >
                  No Data Found!
                </td>
              </tr>
            </tbody>
          )}
        </table>
      </div>
    </div>
  );
};

const mapStateToProps = (state) => ({
  columnNames: state.system.screenColumnPreferences,
  allSelectedRows: state.system.selectedRows,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  toggleEverythingSelected: (flag) =>
    dispatch(systemActions.toggleEverythingSelected(flag)),
  showActionDropdown: (flag) => dispatch(systemActions.actionDropdown(flag)),
  selectedRows: (data) => dispatch(systemActions.selectedRows(data)),
  toggleAllSelected: (flag) => dispatch(systemActions.toggleAllSelected(flag)),
  allRowsCheckBoxToggler: (data) =>
    dispatch(systemActions.allRowsCheckBoxToggler(data)),
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ReactTableConstructor);
