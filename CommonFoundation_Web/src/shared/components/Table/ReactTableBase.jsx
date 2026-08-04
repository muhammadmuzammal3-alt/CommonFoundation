import React, { useState } from "react";
import { useFlexLayout } from "react-table";
import { useTranslation } from "react-i18next";
import Protect from "../RBAC-HOC/Wrapper";
import { Checkbox } from "../TableCheckBox/TableCheckBox";
import ReactTableConstructor from "./components/ReactTableConstructor";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../system/global-enums";

const ReactTableBase = (props) => {
  const { t } = useTranslation("common");

  const {
    tableConfig,
    columns,
    data,
    setColumnPreferences,
    getCellProps,
    getTrProps,
  } = props;

  const {
    isEditable,
    isResizable,
    serverSideSorting,
    withSearchEngine,
    // manualPageSize,
    pageCount,
    getData,
    screenConfiguration,
    pageSize,
    isUnixforUser,
  } = tableConfig;

  const [filterValue] = useState(null);

  if (
    !columns.find((x) => x.id === "actions") &&
    (screenConfiguration.edit ||
      screenConfiguration.gridAdd ||
      screenConfiguration.preview)
  ) {
    columns.unshift({
      Header: t("actions"),
      id: "actions",
      Cell: (row) => (
        <div className="d-block">
          {screenConfiguration.edit ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="grid_edit"
            >
              <button
                type="button"
                className="table-action-btn disabled_cursor"
                color="link"
                onClick={(event) => {
                  event.stopPropagation();
                  const rowdata = row.cell.row.original;
                  getData(rowdata, GLOBAL_TABLE_ACTIONS.EDIT);
                }}
                disabled={screenConfiguration.unixforUser && !isUnixforUser}
              >
                <span style={{ color: "green" }}>
                  <i className="fa fa-edit" title={t("edit")} />
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}

          {screenConfiguration.duplicateRow &&
          row &&
          row.row.original.isActive ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="grid_duplicate"
            >
              <button
                type="button"
                color="primary"
                className="table-action-btn disabled_cursor"
                onClick={(event) => {
                  event.stopPropagation();
                  const rowdata = row.cell.row.original;
                  getData(rowdata, GLOBAL_TABLE_ACTIONS.DUPLICATE);
                }}
                disabled={screenConfiguration.unixforUser && !isUnixforUser}
              >
                <span style={{ color: "green" }}>
                  <i className="fas fa-clone" title={t("duplicate")} />
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}
          {screenConfiguration.gridAdd ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="grid_add_button"
            >
              <button
                type="button"
                color="primary"
                className="table-action-btn disabled_cursor"
                onClick={(event) => {
                  event.stopPropagation();
                  const rowdata = row.cell.row.original;
                  getData(rowdata, GLOBAL_TABLE_ACTIONS.GRID_ADD);
                }}
              >
                <span style={{ color: "green" }}>
                  <i className="fas fa-plus" title={t("add")} />
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}

          {screenConfiguration.preview && row &&
          !row.row.original.isAverage ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="grid_preview"
            >
              <button
                type="button"
                color="primary"
                className="table-action-btn disabled_cursor"
                onClick={(event) => {
                  event.stopPropagation();
                  const rowdata = row.cell.row.original;
                  getData(rowdata, GLOBAL_TABLE_ACTIONS.PREVIEW);
                }}
              >
                <span style={{ color: "green" }}>
                  <i className="fas fa-eye" title={t("preview")} />
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}
          {screenConfiguration.download ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="grid_download"
            >
              <button
                type="button"
                color="primary"
                className="table-action-btn disabled_cursor"
                onClick={(event) => {
                  event.stopPropagation();
                  const rowdata = row.cell.row.original;
                  getData(rowdata, GLOBAL_TABLE_ACTIONS.DOWNLOAD);
                }}
              >
                <span style={{ color: "green" }}>
                  <i className="fas fa-download" title={t("download")} />
                </span>
              </button>
            </Protect>
          ) : (
            ""
          )}
        </div>
      ),
    });
  }

  if (!columns.find((x) => x.id === "selection")) {
    columns.unshift({
      id: "selection",
      Header: ({ getToggleAllPageRowsSelectedProps }) => (
        <Checkbox {...getToggleAllPageRowsSelectedProps()} />
      ),
      Cell: ({ row }) => <Checkbox {...row.getToggleRowSelectedProps()} />,
    });
  }

  const tableOptions = {
    columns,
    data,
    manualPagination: true,
    manualSortBy: serverSideSorting,
    autoResetPage: false,
    autoResetSortBy: false,
    autoResetSelectedRows: false,
    getRowId: (row) => row.id,
    pageCount,
    initialState: {
      pageIndex: 0,
      pageSize: pageSize ? pageSize : process.env.REACT_APP_PAGE_SIZE,
      globalFilter: withSearchEngine && filterValue ? filterValue : "",
    },
  };

  let tableOptionalHook = [];
  if (isResizable) tableOptionalHook = [useFlexLayout];

  return (
    <div>
      <ReactTableConstructor
        tableConfig={tableConfig}
        tableOptions={tableOptions}
        getCellProps={getCellProps}
        getTrProps={getTrProps}
        tableOptionalHook={tableOptionalHook}
        setColumnPreferences={setColumnPreferences}
        key={isResizable || isEditable ? "modified" : "common"}
      />
    </div>
  );
};

export default ReactTableBase;
