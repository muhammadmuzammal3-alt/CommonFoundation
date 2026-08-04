import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Collapse } from "reactstrap";
import UserForm from "./UsersForm";
import { userConstants, filterTypesConstant } from "../../Constants";
import {
  fileName,
  headerTitle,
  updateObject,
  exportPdfUtility,
  allSharedComponents,
  setColumnPreferencesUtility,
  initialColumnPreferencesUtility,
} from "../../../../shared";
import {
  SCREENS_IDS,
  EXPORT_TYPES,
  GENERIC_CRUD,
  EXPORT_OPTIONS,
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../system";
import {
  userActions,
  roleActions,
  systemActions,
  userGroupActions,
  userTypesActions,
  organizationActions,
} from "../../Redux/Actions";

//You can extract any shared component needed from here.
const {
  Toolbar,
  Protect,
  ScreenTitle,
  FilterBanner,
  FilterPlugin,
  DragableModal,
  ReactDataTable,
  SelectAllBanner,
  ExcelLink,
} = allSharedComponents;

const componentName = "Users";

const { USERS_SCREEN_ID } = SCREENS_IDS;
const { COMPONENT_NAME, ASSOCIATED_USERGROUPS } = userConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

//Default grid state of Table when we comes on screen.
const defaultGridState = {
  index: 1,
  pageSize: 10,
  sortBy: null,
  filterExpression: null,
};

//Default Form state of screen.
const defaultFormState = {
  email: "",
  userName: "",
  telephone: "",
  userType: null,
  isActive: true,
  disable: false,
  organization: null,
};

// You can specify screen configuration here,
// Means which functionality you need to have on this screen.
const screenConfiguration = {
  edit: true,
  actionEdit: true,
  addNew: true,
  delete: true,
  filter: true,
  exportCsv: true,
  exportPdf: true,
  pagination: true,
  exportExcel: true,
  checkboxColumn: true,
  serverSideSorting: true,
};

const UserPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "userName",
      Header: "users_user_name",
      accessor: "userName",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },

    {
      id: "userType.name",
      Header: "user_types",
      accessor: "userType.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "organization.name",
      Header: "organizations",
      accessor: "organization.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "email",
      Header: "users_email",
      accessor: "email",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "telephone",
      Header: "users_telephone",
      accessor: "telephone",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
  ];

  //Defualt states initializations
  const excelLinkRef = useRef();
  const csvLinkRef = useRef();
  const toolbarChild = useRef();
  const [formModal, setFormModal] = useState(false);
  const [model, setmodel] = useState(defaultFormState);
  const [headerExport, setHeaderExport] = useState([]);
  const [selectedRoles, setselectedRoles] = useState();
  const [headers, setHeaders] = useState(ColumnHeaders);
  const [collapseState, setCollapseState] = useState(false);
  const [exportType, setExportType] = useState(EXPORT_TYPES.PDF);
  const [excelDownloadData, setexcelDownloadData] = useState([]);
  const [gridState, setgridState] = React.useState(defaultGridState);
  const [exportOption, setExportOption] = useState(EXPORT_OPTIONS.GRID_DATA);
  const [isMultiEditEnabled, setIsMultiEditEnabled] = useState(false);

  const [readOnly, setReadOnly] = useState(false);

  const toggle = (flag) => {
    setFormModal(!formModal); //Used to toggle Modal Form of screen.

    if (!flag) {
      props.resetUserRoles();
      props.setAssociatedUserGroups([]);
      setIsMultiEditEnabled(false);
      if (readOnly) setReadOnly(false);
    }
  };

  const resetModel = () => {
    setmodel(defaultFormState); //Used to empty screen modal form fields.
  };

  //Used to toggle Collapse of Filter Component
  const toggleCollapse = (flag) =>
    setCollapseState(flag !== undefined ? flag : !collapseState);

  //You can Extract any data OR Function that this component receive as PROPS
  const {
    rowData,
    isModalFormVisibleValue,
    isExportModalCloseValue,
    user: {
      items,
      total,
      numberOfPages,
      allItemsForExport,
      itemCountInCurrentPage,
    },
  } = props;

  // Used to Save New Table Column ORDER and VISIBILITY on server
  // and update the current table state.
  const setColumnPreferences = (visibleColumns, changeOrder = false) => {
    setColumnPreferencesUtility(
      props.screenPreferences,
      USERS_SCREEN_ID,
      props.userId,
      visibleColumns,
      ColumnHeaders,
      changeOrder,
      setHeaderExport,
      setHeaders
    );
  };

  //Used to Initialize table ORDER and VISIBILITY according to user Preferences
  useEffect(() => {
    // Get data from server
    props.getAllOrganizations();
    props.getAllUserTypes();
    props.getAllUserGroups();
    props.getAllRoles();

    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      USERS_SCREEN_ID,
      ColumnHeaders,
      setHeaders
    );
    //eslint-disable-next-line
  }, []);

  //Used to Get data from server according to new filter applied.
  const filter = (expression) => {
    setgridState(updateObject(gridState, { filterExpression: expression }));
    props.getAllItems(
      gridState.pageSize,
      defaultGridState.index,
      gridState.sortBy,
      expression
    );

    //Closed filter collapse after filter is applied.
    if (expression) toggleCollapse();
    else toggleCollapse(false);
  };

  //Used in Table and Toolbar in order to handle EDIT and DELETE actions.
  const getColumnData = (data, action) => {
    props.resetUserRoles(); //  Reset Previous User Roles

    if (action === GLOBAL_TABLE_ACTIONS.EDIT) {
      //Edit Case
      setmodel(data); //  Update Form Data
      if (data.id) {
        props.getAllUserRoles(data.id); // Get New User Roles
      }
      toggle(true); //  Open Form Modal
    } else if (action === GLOBAL_TABLE_ACTIONS.MULTI_EDIT) {
      //Multi-Edit Case
      setmodel(data);
      setIsMultiEditEnabled(true);
      if (data.id) {
        props.getAllUserRoles(data.id); // Get New User Roles
      }
      toggle(true);
    } else if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      //Delete Case
      if (props.everythingSelected) {
        // In case user has selected all items across all pages.
        props.deleteAllSelectedItems({ ids: data }, gridState);
      } else {
        setmodel(defaultFormState);
        props.deleteMultiItems({ ids: data }, gridState);
      }
    }
  };

  const fetchData = React.useCallback(
    ({ pageSize, index, sortBy }) => {
      // This will get called when the table needs new data
      // You could fetch your data from literally anywhere,
      // even a server.

      setgridState((state) =>
        updateObject(state, {
          pageSize,
          index,
          sortBy,
          filterExpression: gridState.filterExpression,
        })
      );

      props.getAllItems(pageSize, index, sortBy, gridState.filterExpression);
    }, //eslint-disable-next-line
    [gridState]
  );

  //Used to export PDF
  const exportPdf = (itemsPDF) => {
    exportPdfUtility(
      itemsPDF,
      headerExport,
      props.filterExpression,
      componentName
    );
  };

  //Used to export EXCEL
  const exportExcel = () => {
    setTimeout(() => {
      excelLinkRef.current.save();
    }, 1000);
    toolbarChild.current.closeExportModal(); //Close export modal
  };

  //Used to export CSV
  const exportCSV = () => {
    setTimeout(() => {
      csvLinkRef.current.link.click();
    }, 1000);
    toolbarChild.current.closeExportModal(); //Close export modal
  };

  //Used to Export data according to selected option.
  const exportData = (exportType, exportOption, selectedRows) => {
    setExportType(exportType); //PDF or EXCEL
    setExportOption(exportOption); // Grid data OR all data OR slected rows

    //Excel case
    if (exportType === EXPORT_TYPES.EXCEL) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        setexcelDownloadData(items);
        exportExcel();
        //All data
      } else if (exportOption === EXPORT_OPTIONS.ALL_DATA) {
        props.getAllItemsForExport(
          total,
          defaultGridState.index,
          gridState.sortBy,
          gridState.filterExpression
        );
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(
            total,
            defaultGridState.index,
            gridState.sortBy,
            gridState.filterExpression
          );
        } else if (selectedRows.length > 0) {
          setexcelDownloadData(selectedRows);
          exportExcel();
        }
      }
    }
    //CSV case
    if (exportType === EXPORT_TYPES.CSV) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        setexcelDownloadData(items);
        exportCSV();
        //All data
      } else if (exportOption === EXPORT_OPTIONS.ALL_DATA) {
        props.getAllItemsForExport(
          total,
          defaultGridState.index,
          gridState.sortBy,
          gridState.filterExpression
        );
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(
            total,
            defaultGridState.index,
            gridState.sortBy,
            gridState.filterExpression
          );
        } else if (selectedRows.length > 0) {
          setexcelDownloadData(selectedRows);
          exportCSV();
        }
      }
    }
    //PDF case
    else if (exportType === EXPORT_TYPES.PDF) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        exportPdf(items);
        //All data
      } else if (exportOption === EXPORT_OPTIONS.ALL_DATA) {
        props.getAllItemsForExport(
          total,
          defaultGridState.index,
          gridState.sortBy,
          gridState.filterExpression
        );
        //Selected rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(
            total,
            defaultGridState.index,
            gridState.sortBy,
            gridState.filterExpression
          );
        } else if (selectedRows.length > 0) {
          exportPdf(selectedRows);
        }
      }
    }
    const dataToSend = {
      screenName: componentName,
      filterExpression:
        gridState.filterExpression === null
          ? "aXNBY3RpdmU9PXRydWU="
          : gridState.filterExpression,
    };

    props.setExportAudit(dataToSend); //Used to LOG export in audit.
  };

  //Whenever user select to export all data and we get updated data from server
  //then this useEffect export corresponding selected option with all data.
  useEffect(() => {
    if (allItemsForExport.length) {
      if (
        (exportType === EXPORT_TYPES.EXCEL &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.EXCEL &&
          exportOption === EXPORT_OPTIONS.SELECTED_ROWS)
      ) {
        setexcelDownloadData([...allItemsForExport]);
        exportExcel();
      } else if (
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.SELECTED_ROWS)
      ) {
        exportPdf([...allItemsForExport]);
      } else if (
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.SELECTED_ROWS)
      ) {
        setexcelDownloadData([...allItemsForExport]);
        exportCSV();
      }

      props.resetAllExportItems();
    }
    //eslint-disable-next-line
  }, [allItemsForExport]);

  //Used to update export headers whenever use changes
  //Table columns ORDER or VISIBILITY
  useEffect(() => {
    const exportArr = [];
    headers.forEach((h) =>
      exportArr.push({ label: t(h.Header), key: h.accessor })
    );
    setHeaderExport(exportArr);
    //eslint-disable-next-line
  }, [headers]);

  //Used to close Form  Modal automatically on successfully submit.
  useEffect(() => {
    if (!isModalFormVisibleValue) {
      toggle();
    }
    props.isModalFormVisible(true);
    //eslint-disable-next-line
  }, [isModalFormVisibleValue]);

  //Used to close Export Modal.
  useEffect(() => {
    if (!isExportModalCloseValue) {
      toolbarChild.current.closeExportModal();
      props.isExportModalClose(true);
    }
    //eslint-disable-next-line
  }, [isExportModalCloseValue]);

  //Whenever user double click on table row this useEffect update the form with
  //selected row data and open the modal in readonly state and if screen does not
  //have modal form just empty data row in redux.
  useEffect(() => {
    if (rowData !== null) {
      setReadOnly(true);
      const object = { disabled: true, ...rowData };
      props.getAllUserRoles(object.id);
      setmodel(object);
      toggle(true);
      props.setRowData(null);
    }
    //eslint-disable-next-line
  }, [rowData]);

  return (
    <Container>
      <Row>
        <Col lg={3}>
          <ScreenTitle
            type={RETRIEVE_All}
            componentName={COMPONENT_NAME}
            componentTitle={"users"}
          />
        </Col>
        <Col lg={9}>
          <Toolbar
            total={total}
            toggle={toggle}
            ref={toolbarChild}
            resetModel={resetModel}
            getData={getColumnData}
            exportData={exportData}
            isFormActivity={formModal}
            ColumnHeaders={ColumnHeaders}
            toggleCollapse={toggleCollapse}
            screenConfiguration={screenConfiguration}
            setColumnPreferences={setColumnPreferences}
          />
        </Col>
      </Row>
      <Row>
        <Col md={12} lg={12}>
          <div className="collapse__wrapper with-shadow mb-0" dir="ltr">
            <Collapse isOpen={collapseState} className="collapse__content">
              <FilterPlugin
                headers={[
                  ...headers,
                  {
                    id: "isActive",
                    Header: "active",
                    accessor: "isActive",
                    type: filterTypesConstant.BOOLEAN,
                  },
                ]}
                filter={filter}
              />
              <hr />
            </Collapse>
          </div>
        </Col>
      </Row>
      <FilterBanner />
      <SelectAllBanner
        total={total}
        currentPageItemCount={itemCountInCurrentPage}
      />
      <Row>
        <DragableModal
          classHandle="handle"
          size="lg"
          toggle={toggle}
          modal={formModal}
          headerTitle={headerTitle(
            "user",
            model.userName,
            model.id,
            model.disabled
          )}
          firstComponentName={COMPONENT_NAME}
          firstSpinnerConstant={RETRIEVE_All + ASSOCIATED_USERGROUPS}
        >
          <UserForm
            model={model}
            toggle={toggle}
            readOnly={readOnly}
            setModel={setmodel}
            gridState={gridState}
            selectedRoles={selectedRoles}
            setselectedRoles={setselectedRoles}
            isMultiEditEnabled={isMultiEditEnabled}
          />
        </DragableModal>
      </Row>
      <Row>
        <Col md={12} lg={12}>
          <Protect itemType={SCREEN_ELEMENT_TYPES.TABLE} itemName="grid">
            <ReactDataTable
              items={items}
              total={total}
              fetchData={fetchData}
              headers={[...headers]}
              getData={getColumnData}
              pageCount={numberOfPages}
              screenConfiguration={screenConfiguration}
              setColumnPreferences={setColumnPreferences}
            />
          </Protect>
        </Col>
      </Row>
      <ExcelLink
        target="_blank"
        exportRef={excelLinkRef}
        headers={headerExport}
        data={excelDownloadData}
        filename={`${fileName(componentName)}`}
      />
      <CSVLink
        target="_blank"
        ref={csvLinkRef}
        className="hidden"
        headers={headerExport}
        data={excelDownloadData}
        filename={`${fileName(componentName)}.csv`}
      />
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  user: state.user,
  rowData: state.system.rowData,
  userId: state.authentication.userId,
  filterExpression: state.system.filterExpression,
  screenPreferences: state.system.columnPreferences,
  everythingSelected: state.system.everythingSelected,
  isModalFormVisibleValue: state.system.isModalFormVisibleValue,
  isExportModalCloseValue: state.system.isExportModalClose,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  deleteMultiItems: (data, gridState) =>
    dispatch(userActions.deleteMultiItems(data, gridState)),
  deleteAllSelectedItems: (data, regrex) =>
    dispatch(userActions.deleteAllSelectedItems(data, regrex)),
  resetAllExportItems: () => dispatch(userActions.resetAllExportItems()),
  getAllItems: (pageSize, pageIndex, sortBy, expression) =>
    dispatch(userActions.getAllItems(pageSize, pageIndex, sortBy, expression)),
  getAllItemsForExport: (pageSize, pageIndex, sortBy, filterExpression) =>
    dispatch(
      userActions.getAllItemsForExport(
        pageSize,
        pageIndex,
        sortBy,
        filterExpression
      )
    ),
  getAllUserRoles: (id) => dispatch(userActions.getAllUserRoles(id)),
  resetUserRoles: () => dispatch(userActions.resetUserRoles()),

  getAllUserTypes: () => dispatch(userTypesActions.getAllUserTypes()),
  getAllUserGroups: () => dispatch(userGroupActions.getAllUserGroups()),
  getAllRoles: () => dispatch(roleActions.getAllRoles()),
  getAllOrganizations: () =>
    dispatch(organizationActions.getAllOrganizations()),

  setAssociatedUserGroups: (data) =>
    dispatch(userActions.setAssociatedUserGroups(data)),

  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
  setExportAudit: (data) => dispatch(systemActions.setExportAudit(data)),
  isModalFormVisible: (flag) =>
    dispatch(systemActions.isModalFormVisible(flag)),
  isExportModalClose: (flag) =>
    dispatch(systemActions.isExportModalClose(flag)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(UserPage);
