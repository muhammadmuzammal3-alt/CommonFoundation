import React from "react";
import { connect } from "react-redux";
import { allSharedComponents } from "../../../../../shared";
import { consolesActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const ServicePointsTab = (props) => {
  const gridConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const multiSelectGridConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const tableHeaders = [
    {
      id: "name",
      Header: "service_points_name",
      accessor: "name",
    },
    {
      id: "code",
      Header: "service_points_code",
      accessor: "code",
    },
    {
      id: "ipAddress",
      Header: "service_points_ip_address",
      accessor: "ipAddress",
    },
    {
      id: "computerName",
      Header: "service_points_computer_name",
      accessor: "computerName",
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_service_points",
    btnDelete: "btn_delete_service_points",
    grid: "grid_service_points",
  };

  return (
    <>
      <MultiSelectTabComponent
        tableHeaders={[...tableHeaders]}
        gridConfiguration={gridConfiguration}
        multiSelectGridConfiguration={multiSelectGridConfiguration}
        headerTitle="service_points"
        elementPrivilegesKeys={elementPrivilegesKeys}
        toastMessage="please_select_service_point"
        gridData={props.consolesServicePoints}
        gridAllData={props.allServicePoints}
        setGridData={props.setConsolesServicePoints}
        isDisabled={props.model.disabled}
      />
    </>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allServicePoints: state.totalCareServicePoints.allServicePoints,
  consolesServicePoints: state.consoles.consolesServicePoints,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setConsolesServicePoints: (data) =>
    dispatch(consolesActions.setConsolesServicePoints(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsTab);
