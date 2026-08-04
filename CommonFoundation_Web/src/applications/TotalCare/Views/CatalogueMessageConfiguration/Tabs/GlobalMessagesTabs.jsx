import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { allSharedComponents } from "../../../../../shared";
import { catalogueMessageConfigurationActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const GlobalMessagesTab = (props) => {
  const { t } = useTranslation("common");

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
      id: "globalCode",
      Header: "global_messages_code",
      accessor: "globalCode",
    },
    {
      id: "description",
      Header: "global_messages_description",
      accessor: "description",
      filter: "configurationalData",
      Cell: ({ value }) => (value ? t(value) : ""),
    },
    {
      id: "source.name",
      Header: "global_messages_message_type",
      accessor: "source.name",
    },
    {
      id: "globalCategory.description",
      Header: "global_categories",
      accessor: "globalCategory.description",
      filter: "configurationalData",
      Cell: ({ value }) => (value ? t(value) : ""),
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_global_messages",
    btnDelete: "btn_delete_global_messages",
    grid: "grid_global_messages",
  };

  return (
    <>
      <MultiSelectTabComponent
        tableHeaders={[...tableHeaders]}
        gridConfiguration={gridConfiguration}
        multiSelectGridConfiguration={multiSelectGridConfiguration}
        headerTitle="global_messages"
        elementPrivilegesKeys={elementPrivilegesKeys}
        toastMessage="please_select_global_message"
        gridData={props.globalMessages}
        gridAllData={props.allClosingGlobalMessages}
        setGridData={props.setAssociatedGlobalMessages}
        isDisabled={props.model.disabled}
      />
    </>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allClosingGlobalMessages: state.globalMessages.allClosingGlobalMessages,
  globalMessages: state.catalogueMessageConfiguration.globalMessages,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setAssociatedGlobalMessages: (data) =>
    dispatch(
      catalogueMessageConfigurationActions.setAssociatedGlobalMessages(data)
    ),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GlobalMessagesTab);
