import React from "react";
import { useTranslation } from "react-i18next";
import Protect from "../RBAC-HOC/Wrapper";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../system/global-enums";
import ReactTableConstructor from "./components/ReactTableConstructor";

const ReactTableBase = (props) => {
  const { t } = useTranslation("common");

  const { tableConfig, data, columns, getTrProps, getCellProps } = props;

  const { getData, screenConfiguration } = tableConfig;

  if (!columns.find((x) => x.id === "actions") && screenConfiguration.preview) {
    columns.unshift({
      Header: t("actions"),
      id: "actions",
      Cell: (row) => (
        <div className="d-block">
          {screenConfiguration.preview ? (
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
        </div>
      ),
    });
  }

  const tableOptions = {
    columns,
    data,
  };

  return (
    <div>
      <ReactTableConstructor
        tableConfig={tableConfig}
        tableOptions={tableOptions}
        getCellProps={getCellProps}
        getTrProps={getTrProps}
      />
    </div>
  );
};

export default ReactTableBase;
