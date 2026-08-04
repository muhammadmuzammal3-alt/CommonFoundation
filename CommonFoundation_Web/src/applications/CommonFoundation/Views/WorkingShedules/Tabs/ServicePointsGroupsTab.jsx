import React from "react";
import { connect } from "react-redux";
import { allSharedComponents } from "../../../../../shared";
import { workingSchedulesActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const ServicePointsGroupsTab = (props) => {
    const gridConfiguration = {
        edit: false,
        delete: false,
        view: false,
        actionColumn: false,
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
                gridData={props.servicePointsGroups}
                gridAllData={props.allServiceGroups}
                setGridData={props.setAssociatedServicePointsGroups}
                isDisabled={props.model.disabled}
                removeAddButton={true}
            />
        </>
    );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
    servicePointsGroups: state.workingSchedules.servicePointsGroups,
    allServiceGroups: state.serviceGroups.allServiceGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
    setAssociatedServicePointsGroups: (data) =>
        dispatch(workingSchedulesActions.setAssociatedServicePointsGroups(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsGroupsTab);
