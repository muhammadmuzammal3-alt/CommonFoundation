import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import {
  allSharedComponents,
  UTCToDateTimeFormatAudit,
} from "../../../../../shared";

//You can extract any shared component needed from here.
const { ReactTableWithoutPagination } = allSharedComponents;

const ActivationHistory = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const gridConfiguration = {
    edit: false,
    view: false,
    delete: false,
    actionColumn: false,
    checkboxColumn: false,
  };

  const tableHeaders = [
    {
      id: "currentState",
      Header: "current_state",
      accessor: "currentState",
      Cell: (props) => {
        return props.cell.value ? t("activation") : t("inactivation");
      },
    },
    {
      id: "since",
      Header: "since",
      accessor: "since",
      Cell: ({ value }) => (value ? UTCToDateTimeFormatAudit(value) : ""),
    },
    {
      id: "until",
      Header: "until",
      accessor: "until",
      Cell: ({ value }) => (value ? UTCToDateTimeFormatAudit(value) : ""),
    },
  ];

  return (
    <div className="role-card p-2 DetailedViewTable">
      <h4>{t("activation_history")}</h4>
      <ReactTableWithoutPagination
        columns={[...tableHeaders]}
        data={[...props.allActivationHistory]}
        tableConfiguration={gridConfiguration}
      />
    </div>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allActivationHistory: state.totalCareServicePoints.allActivationHistory,
});

// mapping action and store the function via props
export default connect(mapStateToProps)(ActivationHistory);
