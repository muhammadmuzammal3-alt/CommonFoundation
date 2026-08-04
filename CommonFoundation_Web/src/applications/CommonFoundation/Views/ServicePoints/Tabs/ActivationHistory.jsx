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
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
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
    <div className="DetailedViewTable wrapper-padding">
      <h4>{t("activation_history")}</h4>
      <ReactTableWithoutPagination
        columns={[...tableHeaders]}
        data={[...props.activationHistory]}
        tableConfiguration={gridConfiguration}
      />
    </div>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  activationHistory: state.servicePoints.activationHistory,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({});
// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(ActivationHistory);
