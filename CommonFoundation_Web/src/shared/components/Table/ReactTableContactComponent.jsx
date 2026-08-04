/* eslint-disable jsx-a11y/anchor-is-valid */
import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { Table, Input } from "reactstrap";
import { useTranslation } from "react-i18next";
import { useTable, useRowSelect, useFilters } from "react-table";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../system/global-enums";
import Protect from "../RBAC-HOC/Wrapper";
import { UTCToDateFormat } from "../..";
import AlertModal from "../AlertModal/AlertModal";
import { systemActions } from "../../../redux/actions";
import DeleteAlertModal from "../AlertModal/DeleteAlertModal";
import { Checkbox } from "../TableCheckBox/TableCheckBox";
/**
 * As in the previous versions, any react table needs colums where at the core we have a field Header, and accessor
 * As in the previous versions, a react table has data that consist of an array of JSONs
 */
let DeleteRowData;
let ViewRowData;

// Define a default UI for filtering
function DefaultColumnFilter({
  column: { filterValue, preFilteredRows, setFilter },
}) {
  const count = preFilteredRows.length;
  return (
    <>
      <Input
        value={filterValue || ""}
        onChange={(e) => {
          setFilter(e.target.value || undefined); // Set undefined to remove the filter entirely
        }}
        placeholder={`Search ${count} records...`}
        className="tab_filter"
      ></Input>
    </>
  );
}

const ReactTableContactComponent = (props) => {
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);
  const toggle = () => {
    setModal((prevState) => !prevState);
  };

  const [contactDeleteModal, setContactDeleteModal] = useState(false);
  const contactDeleteToggle = () => {
    setContactDeleteModal((prevState) => !prevState);
  };

  const {
    columns,
    data,
    getData = null,
    onDblClick = null,
    selectedRowId = null,
    setselectedRow = null,
  } = props;

  const deleteHandler = () => {
    toggle();
    getData(DeleteRowData, GLOBAL_TABLE_ACTIONS.DELETE);
  };

  const contactDeleteHandler = () => {
    getData(DeleteRowData, GLOBAL_TABLE_ACTIONS.CONTACT_DELETE);
  };

  const setSelection = (id, e) => {
    setselectedRow({ id, value: e.target.checked });
  };
  const setRows = (rows) => {
    props.setSelectedMachineRows(rows);
  };

  const CheckBox = ({ id }) => (
    <input
      id={id}
      name={id}
      checked={id === selectedRowId.id && selectedRowId.value === true}
      onChange={(e) => {
        setSelection(id, e);
      }}
      type="checkbox"
    />
  );
  // you can get the react table functions by using the hook useStable
  if (
    getData &&
    !columns.find((x) => x.id === "delete") &&
    props.tableConfiguration.actionColumn
  ) {
    columns.push({
      Header: t("actions"),
      id: "delete",
      accessor: () => "delete",
      Cell: (row) => (
        <div>
          {props.tableConfiguration.remove ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName={props.itemName}
            >
              <button
                type="button"
                disabled={props.disabled}
                className="cursor_pointer table-action-btn disabled_cursor p-0 mr-2"
                onClick={() => {
                  DeleteRowData = row.cell.row.original;
                  toggle();
                }}
              >
                <span style={{ color: "red" }}>
                  <i className="fa fa-minus-circle mr-1" />
                  {t("remove")}
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}
          {props.tableConfiguration.contactDelete ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName={props.itemName}
            >
              <button
                type="button"
                disabled={props.disabled}
                className="cursor_pointer table-action-btn disabled_cursor p-0 mr-2"
                onClick={() => {
                  DeleteRowData = row.cell.row.original;
                  contactDeleteToggle();
                }}
              >
                <span style={{ color: "red" }}>
                  <i className="fa fa-trash mr-1" />
                  {t("delete")}
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}
          {props.tableConfiguration.delete ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName={props.itemName}
            >
              <button
                type="button"
                disabled={props.disabled}
                className="cursor_pointer table-action-btn disabled_cursor p-0 mr-2"
                onClick={() => {
                  DeleteRowData = row.cell.row.original;
                  toggle();
                }}
              >
                <span style={{ color: "red" }}>
                  <i className="fa fa-trash mr-1" />
                  {t("delete")}
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}
          {props.tableConfiguration.edit ? (
            <button
              type="button"
              className="cursor_pointer table-action-btn disabled_cursor "
              color="link"
              onClick={(event) => {
                event.stopPropagation();
                const rowData = row.cell.row.original;
                getData(rowData, GLOBAL_TABLE_ACTIONS.EDIT);
              }}
            >
              <span style={{ color: "green" }}>
                <i className="fa fa-edit" />
                {t("edit")}
              </span>
            </button>
          ) : (
            ""
          )}
          {props.tableConfiguration.view ? (
            // eslint-disable-next-line jsx-a11y/interactive-supports-focus
            <a
              role="button"
              color="primary"
              className="cursor_pointer table-action-btn disabled_cursor"
              onKeyPress={() => {}}
              onClick={() => {
                ViewRowData = row.cell.row.original;
                getData(ViewRowData, GLOBAL_TABLE_ACTIONS.VIEW);
              }}
            >
              <span className="d-block" style={{ color: "primary" }}>
                <i className="fas fa-laptop mr-1" />
                {t("machine")}
              </span>
            </a>
          ) : (
            ""
          )}
        </div>
      ),
    });
  }
  if (
    !columns.find((x) => x.id === "selection") &&
    props.tableConfiguration.checkboxColumn
  ) {
    columns.unshift({
      id: "selection",
      Header: ({ getToggleAllRowsSelectedProps }) => (
        <Checkbox {...getToggleAllRowsSelectedProps()} />
      ),
      Cell: ({ row }) => <Checkbox {...row.getToggleRowSelectedProps()} />,
    });
  }

  const filterTypes = {
    date: (rows, id, filterValue) => {
      return rows.filter((row) => {
        const rowValue = row.values[id];
        return rowValue !== undefined
          ? String(UTCToDateFormat(rowValue)).startsWith(String(filterValue))
          : true;
      });
    },
    // Or, override the default text filter to use
    // "startWith"
    text: (rows, id, filterValue) => {
      return rows.filter((row) => {
        const rowValue = row.values[id];
        return rowValue !== undefined
          ? String(rowValue)
              .toLowerCase()
              .startsWith(String(filterValue).toLowerCase())
          : true;
      });
    },
    configurationalData: (rows, id, filterValue) => {
      return rows.filter((row) => {
        const rowValue = row.values[id];
        return rowValue !== undefined
          ? String(t(rowValue))
              .toLowerCase()
              .startsWith(String(filterValue).toLowerCase())
          : true;
      });
    },
    concatenateData: (rows, id, filterValue) => {
      return rows.filter((row) => {
        const rowValue = row.values[id];
        return rowValue !== undefined
          ? String(rowValue.map((x) => x.name))
              .toLowerCase()
              .includes(String(filterValue).toLowerCase())
          : true;
      });
    },
  };

  const defaultColumn = React.useMemo(
    () => ({
      // Let's set up our default Filter UI
      Filter: DefaultColumnFilter,
    }),
    []
  );

  const {
    getTableProps,
    getTableBodyProps,
    headerGroups,
    rows,
    prepareRow,
    selectedFlatRows,
  } = useTable(
    {
      columns,
      data,
      defaultColumn, // Be sure to pass the defaultColumn option
      filterTypes,
    },
    useFilters, // useFilters!
    useRowSelect
  );

  let selectedRowsIds = [];

  useEffect(() => {
    if (selectedFlatRows.length > 0) {
      selectedFlatRows.forEach((row) => {
        // eslint-disable-next-line
        selectedRowsIds = [...selectedRowsIds, row.original.id];
      });
      setRows(selectedRowsIds);
    }
  }, [selectedFlatRows]);

  //Used to close Modal automatically on successfully submit.
  useEffect(() => {
    if (!props.isDeleteModalCloseValue) {
      contactDeleteToggle();
    }
    props.isDeleteModalClose(true);
    //eslint-disable-next-line
  }, [props.isDeleteModalCloseValue]);

  return (
    <>
      <Table responsive {...getTableProps()}>
        <thead>
          {headerGroups.map((headerGroup) => (
            <tr
              className={
                setselectedRow
                  ? "checkbox-firstchild-double"
                  : props.nestedModal === undefined ||
                    props.nestedModal === false
                  ? ""
                  : "checkbox-firstchild-single"
              }
              {...headerGroup.getHeaderGroupProps()}
            >
              {setselectedRow ? <th /> : <th className="d-none" />}

              {headerGroup.headers.map((column) => {
                // three new addition to column: isSorted, isSortedDesc, getSortByToggleProps
                const { render, getHeaderProps, isSorted, isSortedDesc } =
                  column;
                const extraClass = isSorted
                  ? isSortedDesc
                    ? "desc"
                    : "asc"
                  : "";
                return (
                  <th
                    className={`${extraClass} border_bottom`}
                    // getHeaderProps now receives a function
                    {...getHeaderProps()}
                  >
                    {typeof render("Header") === "string"
                      ? t(render("Header"))
                      : render("Header")}
                    {/* Render the columns filter UI */}
                    {props.tableConfiguration.filter ? (
                      <div className="filter-margin">
                        {column.canFilter ? column.render("Filter") : null}
                      </div>
                    ) : (
                      ""
                    )}
                  </th>
                );
              })}
            </tr>
          ))}
        </thead>
        {rows.length > 0 ? (
          <tbody {...getTableBodyProps()}>
            {rows.map((row) => {
              prepareRow(row);
              return (
                <tr
                  onDoubleClick={() =>
                    onDblClick ? onDblClick(row.original) : ""
                  }
                  {...row.getRowProps()}
                >
                  {setselectedRow ? (
                    <td>
                      <CheckBox id={row.original} />
                    </td>
                  ) : (
                    <td className="d-none" />
                  )}

                  {row.cells.map((cell) => (
                    <td {...cell.getCellProps()}>{cell.render("Cell")}</td>
                  ))}
                </tr>
              );
            })}
          </tbody>
        ) : (
          <tbody className="table table--bordered">
            <tr>
              <td className="text-center empty-table-row" colSpan="14">
                No Data Found!
              </td>
            </tr>
          </tbody>
        )}
      </Table>

      <AlertModal
        modal={modal}
        toggle={toggle}
        function={deleteHandler}
        message={t("remove_msg")}
      />
      <DeleteAlertModal
        modal={contactDeleteModal}
        toggle={contactDeleteToggle}
        function={contactDeleteHandler}
        message={t("delete_msg")}
      />
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  isDeleteModalCloseValue: state.system.isDeleteModalCloseValue,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  SelectedRows: (data) => dispatch(systemActions.selectedMachineRows(data)),
  isDeleteModalClose: (data) =>
    dispatch(systemActions.isDeleteModalClose(data)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ReactTableContactComponent);
