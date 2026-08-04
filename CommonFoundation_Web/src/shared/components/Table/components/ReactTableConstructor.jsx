import React, { useEffect } from "react";
import {
  useTable,
  useGlobalFilter,
  usePagination,
  useSortBy,
  useResizeColumns,
  useRowSelect,
  useColumnOrder,
} from "react-table";
import { connect } from "react-redux";
import TableHeader from "./ReactTableHeader";
import BodyReactTable from "./ReactTableBody";
import ReactTablePagination from "./ReactTablePagination";
import { systemActions } from "../../../../redux/actions";

let selectedRows = [];

const ReactTableConstructor = (props) => {
  const {
    tableConfig,
    tableOptions,
    tableOptionalHook,
    getCellProps,
    getTrProps,
  } = props;

  const {
    screenConfiguration,
    isEditable,
    withPagination,
    manualPageSize,
    fetchData,
    total,
    pageCount,
  } = tableConfig;

  const {
    toggleAllRowsSelected,
    isAllRowsSelected,
    getTableProps,
    getTableBodyProps,
    headerGroups,
    rows,
    prepareRow,
    page,
    pageOptions,
    gotoPage,
    previousPage,
    canPreviousPage,
    nextPage,
    canNextPage,
    setPageSize,
    selectedFlatRows,
    allColumns,
    setColumnOrder,
    state: { pageIndex, pageSize, sortBy },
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
    useGlobalFilter,
    useSortBy,
    usePagination,
    useResizeColumns,
    useRowSelect,
    useColumnOrder,
    ...tableOptionalHook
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

  // ***********************************************************************

  useEffect(() => {
    const index = pageIndex ? pageIndex + 1 : 1;
    fetchData({ index, pageSize, sortBy });
    // eslint-disable-next-line
  }, [pageIndex, pageSize]);

  useEffect(() => {
    if (screenConfiguration.serverSideSorting) {
      const index = pageIndex ? pageIndex + 1 : 1;
      fetchData({ index, pageSize, sortBy });
    }
    // eslint-disable-next-line
  }, [sortBy]);

  // header=================================

  useEffect(() => {
    if (
      screenConfiguration.edit ||
      screenConfiguration.gridAdd ||
      screenConfiguration.preview
    ) {
      setColumnOrder(["selection", "actions", ...props.columnNames]);
    } else {
      setColumnOrder(["selection", ...props.columnNames]);
    }
    // eslint-disable-next-line
  }, [props.columnNames]);

  const columnPreferences = props.columnNames;
  const setColumnOrderToSend = () => {
    const preferencesToSend = [];

    allColumns.forEach((item) => {
      if (columnPreferences.includes(item.id)) {
        preferencesToSend.push(item.id);
      }
    });
    props.setColumnPreferences(preferencesToSend, true);
  };

  // header
  return (
    <div className="table_background">
      {withPagination && rows.length > 0 && (
        <div className="pagination-mb">
          <ReactTablePagination
            page={page}
            gotoPage={gotoPage}
            previousPage={previousPage}
            nextPage={nextPage}
            canPreviousPage={canPreviousPage}
            canNextPage={canNextPage}
            pageOptions={pageOptions}
            pageSize={pageSize}
            pageIndex={pageIndex}
            pageCount={pageCount}
            setPageSize={setPageSize}
            manualPageSize={manualPageSize}
            dataLength={total}
            fetchData={fetchData}
            sortBy={sortBy}
          />
        </div>
      )}
      <div
        className={
          withPagination
            ? "table react-table table-striped table-hover overflow-table"
            : "table react-table table-striped table-hover table--not-pagination overflow-table"
        }
      >
        <table
          {...getTableProps()}
          className={
            isEditable ||
            ((screenConfiguration.edit ||
              screenConfiguration.gridAdd ||
              screenConfiguration.preview) &&
              page.length)
              ? "react-table resizable-table-childWidth"
              : "react-table resizable-table"
          }
        >
          <TableHeader
            allColumns={allColumns}
            setColumnOrder={setColumnOrder}
            headerGroups={headerGroups}
            setColumnOrderToSend={setColumnOrderToSend}
            isSorting={screenConfiguration.isSorting}
          />

          {page.length > 0 ? (
            <BodyReactTable
              page={page}
              getTableBodyProps={getTableBodyProps}
              prepareRow={prepareRow}
              getCellProps={getCellProps}
              getTrProps={getTrProps}
            />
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
      {/* {withPagination && (
        <ReactTablePagination
          page={page}
          gotoPage={gotoPage}
          previousPage={previousPage}
          nextPage={nextPage}
          canPreviousPage={canPreviousPage}
          canNextPage={canNextPage}
          pageOptions={pageOptions}
          pageSize={pageSize}
          pageIndex={pageIndex}
          pageCount={pageCount}
          setPageSize={setPageSize}
          manualPageSize={manualPageSize}
          dataLength={total}
          fetchData={fetchData}
          sortBy={sortBy}
        />
      )} */}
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
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ReactTableConstructor);
