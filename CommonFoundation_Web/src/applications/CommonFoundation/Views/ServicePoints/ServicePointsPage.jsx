import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import ServicePointsForm from "./ServicePointsForm";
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
import { filterTypesConstant, servicePointsConstants } from "../../Constants";
import {
  fileName,
  headerTitle,
  updateObject,
  UTCToDateFormat,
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
  globalActions,
  machineActions,
  locationActions,
  servicePointsActions,
  serviceGroupsActions,
  holidayProfilesActions,
  workingSchedulesActions,
  organizationActions,
  contactsActions,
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

const componentName = "ServicePoints";

const { SERVICE_POINTS_SCREEN_ID } = SCREENS_IDS;
const { COMPONENT_NAME } = servicePointsConstants;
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
  name: "",
  code: "",
  ipAddress: "",
  computerName: "",
  inactivationDate: null,
  machine: null,
  location: null,
  holidayProfile: null,
  workingSchedule: null,
  inactivationReason: null,
  isActivated: true,
  isActive: true,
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

const ServicePointsPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "name",
      Header: "service_points_name",
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "code",
      Header: "service_points_code",
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "ipAddress",
      Header: "service_points_ip_address",
      accessor: "ipAddress",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "computerName",
      Header: "service_points_computer_name",
      accessor: "computerName",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "inactivationDate",
      Header: "service_points_inactivation_date",
      accessor: "inactivationDate",
      type: filterTypesConstant.DATE,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (value ? UTCToDateFormat(value) : ""),
    },
    {
      id: "inactivationReason.name",
      Header: "service_points_inactivation_reason",
      accessor: "inactivationReason.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "holidayProfile.name",
      Header: "holiday_profiles",
      accessor: "holidayProfile.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "workingSchedule.name",
      Header: "working_schedules",
      accessor: "workingSchedule.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "machine.name",
      Header: "machines",
      accessor: "machine.serialNumber",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "location.name",
      Header: "locations",
      accessor: "location.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "isActivated",
      Header: "service_points_state",
      accessor: "isActivated",
      type: filterTypesConstant.BOOLEAN,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: (props) => {
        return props.cell.value ? t("active") : t("inactive");
      },
    },
  ];
  const getTrProps = (rowInfo) => {
    if (rowInfo) {
      return {
        style: {
          textDecoration: !rowInfo.original.isActivated ? "line-through" : "",
        },
      };
    }
  };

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
  const [isMultiEditEnabled, setIsMultiEditEnabled] = useState(false);
  const [tab, setTab] = useState(false);

  const [activeTab, setActiveTab] = useState("servicePointsTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
      setFormModal(false);
      setTab(false);
      props.setFormState({});
      props.resetMachineDetail();
    }
    setmodel(defaultFormState); //Used to empty screen modal form fields.
  };

  const toggle = (flag) => {
    if (flag) {
      props.setServiceGroups([]);
      props.resetMachineDetail();
      props.setAssociatedContact([]);
      props.setFormState(defaultFormState);
      setTab(true);
    }
    if (!formModal) {
      setIsMultiEditEnabled(false);
      setActiveTab("servicePointDetailsTab");
    }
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
    servicePoints: {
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
      SERVICE_POINTS_SCREEN_ID,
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
    props.getAllContacts();
    props.getAllMachines();
    props.getAllLocations();
    props.getAllOrganizations();
    props.getAllServiceGroups();
    props.getAllHolidayProfiles();
    props.getAllWorkingSchedules();
    props.getAllInactivationReasons();

    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      SERVICE_POINTS_SCREEN_ID,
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
      setmodel(data);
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
    } else if (action === GLOBAL_TABLE_ACTIONS.MULTI_EDIT) {
      //Multi-Edit Case
      toggle(true);
      setIsMultiEditEnabled(true);
      setmodel(defaultFormState);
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
        isActivated: item.isActivated ? t("active") : t("inactive"),
        inactivationDate: item.inactivationDate
          ? UTCToDateFormat(item.inactivationDate)
          : "",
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
      toggle();
      setTab(false);
      setActiveTab("servicePointsTab");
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
      const object = { disabled: true, ...rowData };
      toggle(true);
      setmodel(object);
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
            componentTitle={"service_points"}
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
                  {
                    id: "service_groups",
                    Header: "service_groups",
                    accessor: "service_groups",
                    type: filterTypesConstant.DROPDOWN_FILTERDATA,
                    relational: filterTypesConstant.NONRELATIONAL,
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
                      active: activeTab === "servicePointsTab",
                    })}
                    onClick={() => {
                      toggleTab("servicePointsTab");
                      resetModel();
                    }}
                  >
                    {t("service_points")}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_disabled">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "servicePointDetailsTab",
                      disabled: !formModal,
                    })}
                  >
                    {!tab
                      ? t("service_point_details")
                      : headerTitle(
                          "service_point_details",
                          model.name,
                          model.id,
                          model.disabled,
                          isMultiEditEnabled
                        )}
                  </NavLink>
                </NavItem>
              </Nav>
              <TabContent activeTab={activeTab}>
                <TabPane tabId="servicePointsTab">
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
                        getTrProps={getTrProps}
                      />
                    </Protect>
                  </div>
                </TabPane>
                <TabPane tabId="servicePointDetailsTab">
                  <div className="vertical__tab_height">
                    <ServicePointsForm
                      model={model}
                      toggle={toggle}
                      gridState={gridState}
                      isMultiEditEnabled={isMultiEditEnabled}
                      tab={tab}
                    />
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

const mapStateToProps = (state) => {
  return {
    rowData: state.system.rowData,
    userId: state.authentication.userId,
    servicePoints: state.servicePoints,
    screenPreferences: state.system.columnPreferences,
    everythingSelected: state.system.everythingSelected,
    filterExpression: state.system.filterExpression,
    isModalFormVisibleValue: state.system.isModalFormVisibleValue,
    isExportModalCloseValue: state.system.isExportModalClose,
  };
};

// Mapping the component's props to the related actions

const mapDispatchToProps = (dispatch) => {
  return {
    deleteMultiItems: (data, gridState) =>
      dispatch(servicePointsActions.deleteMultiItems(data, gridState)),
    deleteAllSelectedItems: (data, regrex) =>
      dispatch(servicePointsActions.deleteAllSelectedItems(data, regrex)),
    resetAllExportItems: () =>
      dispatch(servicePointsActions.resetAllExportItems()),
    getAllItems: (pageSize, pageIndex, sortBy, expression, data) =>
      dispatch(
        servicePointsActions.getAllItems(
          pageSize,
          pageIndex,
          sortBy,
          expression,
          data
        )
      ),
    getAllItemsForExport: (pageSize, pageIndex, sortBy, filterExpression) =>
      dispatch(
        servicePointsActions.getAllItemsForExport(
          pageSize,
          pageIndex,
          sortBy,
          filterExpression
        )
      ),
    getAllServiceGroups: () =>
      dispatch(serviceGroupsActions.getAllServiceGroups()),

    getAllWorkingSchedules: () =>
      dispatch(workingSchedulesActions.getAllWorkingSchedules()),
    getAllHolidayProfiles: () =>
      dispatch(holidayProfilesActions.getAllHolidayProfiles()),
    getAllLocations: () => dispatch(locationActions.getAllLocations()),
    getAllMachines: () => dispatch(machineActions.getAllMachines()),
    resetMachineDetail: () => dispatch(machineActions.resetMachineDetail()),
    getAllInactivationReasons: () =>
      dispatch(globalActions.allInactivationReasons()),
    getAllOrganizations: () =>
      dispatch(organizationActions.getAllOrganizations()),
    getAllContacts: () => dispatch(contactsActions.getAllContacts()),

    setAssociatedContact: (data) =>
      dispatch(servicePointsActions.setAssociatedContact(data)),
    setServiceGroups: (data) =>
      dispatch(servicePointsActions.setServiceGroups(data)),
    setFormState: (data) => dispatch(servicePointsActions.setFormState(data)),
    setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
    setExportAudit: (data) => dispatch(systemActions.setExportAudit(data)),
    isModalFormVisible: (flag) =>
      dispatch(systemActions.isModalFormVisible(flag)),
    isExportModalClose: (flag) =>
      dispatch(systemActions.isExportModalClose(flag)),
  };
};

//mapping action and store the function via props

export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsPage);
