import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import AlertsSetupForm from "./AlertsSetupForm";
import NotificationForm from "./NotificationForm";
import ReminderPage from "./Tabs/Reminder/ReminderPage";
import {
  Col,
  Row,
  Nav,
  NavItem,
  NavLink,
  TabPane,
  Collapse,
  Container,
  TabContent,
} from "reactstrap";
import { filterTypesConstant, alertsSetupConstants } from "../../Constants";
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
  systemActions,
  tcGlobalActions,
  alertsSetupActions,
  alertTemplatesActions,
  servicePointsActions,
  globalMessagesCategoriesActions,
} from "../../Redux/Actions";

//You can extract any shared component needed from here.
const {
  Toolbar,
  Protect,
  ScreenTitle,
  FilterBanner,
  FilterPlugin,
  ReactDataTable,
  SelectAllBanner,
  ExcelLink,
} = allSharedComponents;

const componentName = "AlertsSetup";

const { ALERTS_SETUP_SCREEN_ID } = SCREENS_IDS;
const { COMPONENT_NAME } = alertsSetupConstants;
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
  code: "",
  description: "",
  organizations: [],
  isAlertActive: true,
  severityIds: [],
  globalMessages: [],
  globalCategories: [],
  opperationalStatusIds: [],
  servicePoints: [],
  servicePointGroups: [],
  emails: "",
  users: [],
  userRoles: [],
  userGroups: [],
  contactTypesIds: [],
  notification: {
    sendNotification: true,
    uponTriggered: 1,
    triggerAfter: "",
    ignoreAlert: false,
    ignoreAlertTime: "",
    alertWorkingScheduleId: 1,
    sendNotificationInActive: false,
    notificationAlertTemplate: [],
  },
  reminders: [],
  isActive: true,
};

// You can specify screen configuration here,
// Means which functionality you need to have on this screen.
const screenConfiguration = {
  edit: true,
  addNew: true,
  delete: true,
  filter: true,
  exportCsv: true,
  exportPdf: true,
  pagination: true,
  exportExcel: true,
  duplicateRow: true,
  checkboxColumn: true,
  serverSideSorting: true,
};

const TABS = {
  ALERTS: 1,
  DETAILS: 2,
  NOTIFICATION: 3,
  REMINDER: 4,
};

const AlertsSetupPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "code",
      Header: "alerts_setup_code",
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "description",
      Header: "alerts_setup_description",
      accessor: "description",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "organizations.name",
      Header: "organizations",
      accessor: "organizations",
      type: filterTypesConstant.DROPDOWN_FILTERDATA,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (value ? value.map((x) => x.name).join(" - ") : ""),
    },
    {
      id: "sendNotification",
      Header: "alerts_setup_notification",
      accessor: "sendNotification",
      type: filterTypesConstant.BOOLEAN,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (value ? t("active") : t("inactive")),
    },
    {
      id: "enableReminder",
      Header: "alerts_setup_reminder",
      accessor: "enableReminder",
      type: filterTypesConstant.BOOLEAN,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (value ? t("active") : t("inactive")),
    },
    {
      id: "isAlertActive",
      Header: "alerts_setup_status",
      accessor: "isAlertActive",
      type: filterTypesConstant.BOOLEAN,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (value ? t("active") : t("inactive")),
    },
  ];

  //Defualt states initializations
  const excelLinkRef = useRef();
  const csvLinkRef = useRef();
  const toolbarChild = useRef();
  const [formModal, setFormModal] = useState(false);
  const [model, setmodel] = useState(defaultFormState);
  const [headerExport, setHeaderExport] = useState([]);
  const [headers, setHeaders] = useState(ColumnHeaders);
  const [collapseState, setCollapseState] = useState(false);
  const [exportType, setExportType] = useState(EXPORT_TYPES.PDF);
  const [excelDownloadData, setexcelDownloadData] = useState([]);
  const [gridState, setgridState] = React.useState(defaultGridState);
  const [exportOption, setExportOption] = useState(EXPORT_OPTIONS.GRID_DATA);
  const [tab, setTab] = useState(false);

  const [activeTab, setActiveTab] = useState(TABS.ALERTS);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
      setFormModal(false);
      setTab(false);
      props.setFormState(defaultFormState);
    }
    setmodel(defaultFormState); //Used to empty screen modal form fields.
  };

  const nextTab = () => {
    setActiveTab(activeTab + TABS.ALERTS);
  };
  const previousTab = () => {
    setActiveTab(activeTab - TABS.ALERTS);
  };

  const toggle = (flag) => {
    if (flag) {
      props.setFormState({
        ...defaultFormState,
        users: [],
        reminders: [],
        userRoles: [],
        userGroups: [],
        severityIds: [],
        servicePoints: [],
        globalMessages: [],
        contactTypesIds: [],
        globalCategories: [],
        servicePointGroups: [],
        opperationalStatusIds: [],
      });
      if (formModal) {
        setActiveTab(TABS.DETAILS);
      }
      setTab(true);
    }
    if (!formModal) setActiveTab(TABS.DETAILS);
    setFormModal(!formModal);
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
    alertsSetup: {
      items,
      numberOfPages,
      total,
      allItemsForExport,
      itemCountInCurrentPage,
    },
  } = props;

  // Used to Save New Table Column ORDER and VISIBILITY on server
  // and update the current table state.
  const setColumnPreferences = (visibleColumns, changeOrder = false) => {
    setColumnPreferencesUtility(
      props.screenPreferences,
      ALERTS_SETUP_SCREEN_ID,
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
    props.getAllUsers();
    props.getAllRoles();
    props.getTreeData();
    props.getAllUserGroups();
    props.getAllContactTypes();
    props.getAllServiceGroups();
    props.getAllOrganizations();
    props.getAllServicePoints();
    props.getAllCommunicationChannel();
    props.getAllGlobalMessageWithOutInfo();
    props.getAllCommunicationChannelDynamicFields();

    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      ALERTS_SETUP_SCREEN_ID,
      ColumnHeaders,
      setHeaders
    );
    //eslint-disable-next-line
  }, []);

  //Used to Get data from server according to new filter applied.
  const filter = (expression, data) => {
    setgridState(
      updateObject(gridState, {
        filterExpression: expression,
        filterData: data,
      })
    );
    props.getAllItems(
      gridState.pageSize,
      defaultGridState.index,
      gridState.sortBy,
      expression,
      data
    );

    //Closed filter collapse after filter is applied.
    if (expression) toggleCollapse();
    else toggleCollapse(false);
  };

  //Used in Table and Toolbar in order to handle EDIT and DELETE actions.
  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.EDIT) {
      //Edit Case
      props.getAlertModalDataById(data.id);
      setmodel(data);
    } else if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      //Delete Case
      if (props.everythingSelected) {
        // In case user has selected all items across all pages.
        props.deleteAllSelectedItems({ ids: data }, gridState);
      } else {
        setmodel(defaultFormState);
        props.deleteMultiItems({ ids: data }, gridState);
      }
    } else if (action === GLOBAL_TABLE_ACTIONS.DUPLICATE) {
      const { id, code, ...object } = data;
      props.getAlertModalDataById(id);
      setmodel(object);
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

  const updatedRecord = (items) => {
    return items.map((item) => {
      return {
        ...item,
        organizations: item.organizations.map((x) => x.name).join(" - "),
        sendNotification: item.sendNotification ? t("active") : t("inactive"),
        enableReminder: item.enableReminder ? t("active") : t("inactive"),
        isAlertActive: item.isAlertActive ? t("active") : t("inactive"),
      };
    });
  };

  //Used to Export data according to selected option.
  const exportData = (exportType, exportOption, selectedRows) => {
    setExportType(exportType); //PDF or EXCEL
    setExportOption(exportOption); // Grid data OR all data OR slected rows

    //Excel case
    if (exportType === EXPORT_TYPES.EXCEL) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        setexcelDownloadData(updatedRecord(items));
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
          setexcelDownloadData(updatedRecord(selectedRows));
          exportExcel();
        }
      }
    }
    //CSV case
    if (exportType === EXPORT_TYPES.CSV) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        setexcelDownloadData(updatedRecord(items));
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
          setexcelDownloadData(updatedRecord(selectedRows));
          exportCSV();
        }
      }
    }
    //PDF case
    else if (exportType === EXPORT_TYPES.PDF) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        exportPdf(updatedRecord(items));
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
          exportPdf(updatedRecord(selectedRows));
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
        setexcelDownloadData(updatedRecord([...allItemsForExport]));
        exportExcel();
      } else if (
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.SELECTED_ROWS)
      ) {
        exportPdf(updatedRecord([...allItemsForExport]));
      } else if (
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.SELECTED_ROWS)
      ) {
        setexcelDownloadData(updatedRecord([...allItemsForExport]));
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
      setFormModal(!formModal);
      setTab(false);
      setActiveTab(TABS.REMINDER);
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
      props.getAlertModalDataById(rowData.id);
    }
    //eslint-disable-next-line
  }, [rowData]);

  // set Modal Data
  useEffect(() => {
    if (props.alertModalData !== null) {
      toggle(true);
      if (rowData !== null) {
        // readonly case
        const object = { disabled: true, ...props.alertModalData };
        setmodel(object);
        props.setFormState(object);
        props.setAlertsSetupId(props.alertModalData.id);
      } else if ("code" in model) {
        // edit case
        let orgIds = {
          ids: props.alertModalData.organizations.map((org) => org.id),
        };
        setmodel(props.alertModalData);
        props.setFormState(props.alertModalData);
        props.setAlertsSetupId(props.alertModalData.id);
        props.getAllTemplatesByOragnization(orgIds);
      } else {
        // duplicate case
        const { id, code, reminders, ...object } = props.alertModalData;
        delete object.notification.id;
        setmodel({ ...object, reminders: [] });
        props.setFormState({ ...object, reminders: [] });
      }
      props.setAlertModalData(null);
      props.setRowData(null);
    }
    // eslint-disable-next-line
  }, [props.alertModalData]);

  return (
    <Container>
      <Row>
        <Col lg={3}>
          <ScreenTitle
            type={RETRIEVE_All}
            componentName={COMPONENT_NAME}
            componentTitle={"alerts_setup"}
          />
        </Col>
        <Col lg={9}>
          <Toolbar
            isDisabled={tab}
            total={total}
            toggle={toggle}
            ref={toolbarChild}
            resetModel={resetModel}
            getData={getColumnData}
            exportData={exportData}
            ColumnHeaders={ColumnHeaders}
            toggleCollapse={toggleCollapse}
            screenConfiguration={screenConfiguration}
            setColumnPreferences={setColumnPreferences}
          />
        </Col>
      </Row>
      <Row>
        <Col md={12} lg={12}>
          <div className="collapse__wrapper with-shadow" dir="ltr">
            <Collapse isOpen={collapseState} className="collapse__content">
              {" "}
              <FilterPlugin
                headers={[
                  ...headers,
                  {
                    id: "isActive",
                    Header: t("active"),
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
        <Col md={12} lg={12}>
          <div className="tabs__background">
            <div className="tabs_border_top">
              <Nav tabs className="mb-2">
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === TABS.ALERTS,
                    })}
                    onClick={() => {
                      toggleTab(TABS.ALERTS);
                      resetModel();
                    }}
                  >
                    {t("alerts_setup")}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_disabled">
                  <NavLink
                    className={classnames123({
                      active: activeTab === TABS.DETAILS,
                      disabled: !model.disabled,
                    })}
                    onClick={() => {
                      setActiveTab(TABS.DETAILS);
                    }}
                  >
                    {!tab
                      ? t("alerts_setup_details")
                      : headerTitle(
                          "alerts_setup_details",
                          model.description,
                          model.id,
                          model.disabled
                        )}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_disabled">
                  <NavLink
                    className={classnames123({
                      active: activeTab === TABS.NOTIFICATION,
                      disabled: !model.disabled,
                    })}
                    onClick={() => {
                      setActiveTab(TABS.NOTIFICATION);
                    }}
                  >
                    {t("alerts_setup_notification")}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_disabled">
                  <NavLink
                    className={classnames123({
                      active: activeTab === TABS.REMINDER,
                      disabled: !model.id,
                    })}
                    onClick={() => {
                      setActiveTab(TABS.REMINDER);
                    }}
                  >
                    {props.alertsSetup.formState.description !== ""
                      ? `${t("alerts_setup_reminder")} - ${
                          props.alertsSetup.formState.description
                        }`
                      : t("alerts_setup_reminder")}
                  </NavLink>
                </NavItem>
              </Nav>
              <TabContent activeTab={activeTab}>
                <TabPane tabId={TABS.ALERTS}>
                  <div className="vertical__tab_height">
                    <Protect
                      itemType={SCREEN_ELEMENT_TYPES.TABLE}
                      itemName="grid"
                    >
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
                  </div>
                </TabPane>
                <TabPane tabId={TABS.DETAILS}>
                  <div className="vertical__tab_height">
                    <AlertsSetupForm
                      tab={tab}
                      model={model}
                      nextTab={nextTab}
                      gridState={gridState}
                    />
                  </div>
                </TabPane>
                <TabPane tabId={TABS.NOTIFICATION}>
                  <div className="vertical__tab_height">
                    <NotificationForm
                      tab={tab}
                      model={model}
                      nextTab={nextTab}
                      previousTab={previousTab}
                      gridState={gridState}
                      formModal={formModal}
                      activeTab={activeTab}
                    />
                  </div>
                </TabPane>
                <TabPane tabId={TABS.REMINDER}>
                  <div className="vertical__tab_height">
                    <ReminderPage model={model} />
                  </div>
                </TabPane>
              </TabContent>
            </div>
          </div>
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
  rowData: state.system.rowData,
  userId: state.authentication.userId,
  alertsSetup: state.alertsSetup,
  alertModalData: state.alertsSetup.alertModalData,
  filterExpression: state.system.filterExpression,
  screenPreferences: state.system.columnPreferences,
  everythingSelected: state.system.everythingSelected,
  isExportModalCloseValue: state.system.isExportModalClose,
  isModalFormVisibleValue: state.system.isModalFormVisibleValue,
});

// Mapping the component's props to the related actions

const mapDispatchToProps = (dispatch) => ({
  deleteMultiItems: (data, gridState) =>
    dispatch(alertsSetupActions.deleteMultiItems(data, gridState)),
  deleteAllSelectedItems: (data, regrex) =>
    dispatch(alertsSetupActions.deleteAllSelectedItems(data, regrex)),
  resetAllExportItems: () => dispatch(alertsSetupActions.resetAllExportItems()),
  getAllItems: (pageSize, pageIndex, sortBy, expression, data) =>
    dispatch(
      alertsSetupActions.getAllItems(
        pageSize,
        pageIndex,
        sortBy,
        expression,
        data
      )
    ),
  getAllItemsForExport: (pageSize, pageIndex, sortBy, filterExpression) =>
    dispatch(
      alertsSetupActions.getAllItemsForExport(
        pageSize,
        pageIndex,
        sortBy,
        filterExpression
      )
    ),
  getAlertModalDataById: (id) =>
    dispatch(alertsSetupActions.getAlertModalDataById(id)),
  getAllServicePoints: () =>
    dispatch(servicePointsActions.getAllServicePoints()),
  getAllGlobalMessageWithOutInfo: () =>
    dispatch(alertsSetupActions.getAllGlobalMessageWithOutInfo()),
  getTreeData: () => dispatch(globalMessagesCategoriesActions.getTreeData()),
  getAllUsers: () => dispatch(tcGlobalActions.getAllUsers()),
  getAllRoles: () => dispatch(tcGlobalActions.getAllRoles()),
  getAllUserGroups: () => dispatch(tcGlobalActions.getAllUserGroups()),
  getAllContactTypes: () => dispatch(tcGlobalActions.getAllContactTypes()),
  getAllOrganizations: () => dispatch(tcGlobalActions.getAllOrganizations()),
  getAllServiceGroups: () => dispatch(tcGlobalActions.getAllServiceGroups()),
  getAllCommunicationChannel: () =>
    dispatch(alertTemplatesActions.getAllCommunicationChannel()),
  getAllCommunicationChannelDynamicFields: () =>
    dispatch(alertTemplatesActions.getAllCommunicationChannelDynamicFields()),
  getAllTemplatesByOragnization: (data) =>
    dispatch(alertsSetupActions.getAllTemplatesByOragnization(data)),

  setAlertModalData: (data) =>
    dispatch(alertsSetupActions.setAlertModalData(data)),
  setAlertsSetupId: (id) => dispatch(alertsSetupActions.setAlertsSetupId(id)),
  setFormState: (data) => dispatch(alertsSetupActions.setFormState(data)),
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
  setExportAudit: (data) => dispatch(systemActions.setExportAudit(data)),
  isModalFormVisible: (flag) =>
    dispatch(systemActions.isModalFormVisible(flag)),
  isExportModalClose: (flag) =>
    dispatch(systemActions.isExportModalClose(flag)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(AlertsSetupPage);
