import React from "react";
import { connect } from "react-redux";
import { allSharedComponents } from "../../../../../shared";
import { consolesActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const ServiceGroupsTab = (props) => {
  const gridConfiguration = {
    edit: false,
    delete: true,
    view: false,
    actionColumn: true,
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
      Header: "service_point_groups_name",
      accessor: "name",
    },
    {
      Header: "service_point_groups_code",
      accessor: "code",
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_service_groups",
    btnDelete: "btn_delete_service_groups",
    grid: "grid_service_groups",
  };

  return (
    <>
      <MultiSelectTabComponent
        tableHeaders={[...tableHeaders]}
        gridConfiguration={gridConfiguration}
        multiSelectGridConfiguration={multiSelectGridConfiguration}
        headerTitle="service_groups"
        elementPrivilegesKeys={elementPrivilegesKeys}
        toastMessage="please_select_service_group"
        gridData={props.consolesServiceGroups}
        gridAllData={props.allServiceGroups}
        setGridData={props.setConsolesServiceGroups}
        isDisabled={props.model.disabled}
      />
    </>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allServiceGroups: state.serviceGroups.allServiceGroups,
  consolesServiceGroups: state.consoles.consolesServiceGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setConsolesServiceGroups: (data) =>
    dispatch(consolesActions.setConsolesServiceGroups(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServiceGroupsTab);
