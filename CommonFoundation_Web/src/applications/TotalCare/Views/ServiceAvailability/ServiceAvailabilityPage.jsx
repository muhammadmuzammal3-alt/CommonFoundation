import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Col,
  Container,
  Row,
  Collapse,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
} from "reactstrap";
import ServiceAvailabilityFilter from "./ServiceAvailabilityFilter";
import {
  filterTypesOPTIONSConstant,
  serviceAvailabilityConstants,
} from "../../Constants";
import {
  fileName,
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
  SCREEN_ELEMENT_TYPES,
} from "../../../../system";
import { systemActions, serviceAvailabilityActions } from "../../Redux/Actions";
import ServiceUptimePerDayTab from "./Tabs/ServiceUptimePerDayTab";
import ServicePointServiceUptimePerDayTab from "./Tabs/ServicePointServiceUptimePerDayTab";

//You can extract any shared component needed from here.
const {
  Toolbar,
  Protect,
  ScreenTitle,
  FilterBanner,
  ExpandedReactTable,
  SelectAllBanner,
  ExcelLink,
} = allSharedComponents;

const componentName = "serviceAvailability";

const { SERVICE_AVAILABILITY_ID } = SCREENS_IDS;
const {
  COMPONENT_NAME,
  SERVICE_AVAILABILITY_SERVICE_UPTIME_PER_DAY,
  SERVICE_AVAILABILITY_SERVICE_POINT_SERVICE_UPTIME_PER_DAY,
} = serviceAvailabilityConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

//Default grid state of Table when we comes on screen.
const defaultGridState = {
  index: 1,
  pageSize: 10,
  sortBy: null,
  filterExpression: null,
};

//Default Filter Parameters.
const currentDate = new Date(new Date().setDate(new Date().getDate() - 1))
  .toISOString()
  .slice(0, 10);

const defaultFilterParameters = {
  date: filterTypesOPTIONSConstant.YESTERDAY,
  fromDate: currentDate,
  toDate: currentDate,
  serviceIds: [],
  organizations: [],
  servicePointIds: [],
  servicePointGroupIds: [],
};

// You can specify screen configuration here,
// Means which functionality you need to have on this screen.
const screenConfiguration = {
  delete: false,
  filter: true,
  exportCsv: true,
  exportPdf: true,
  exportExcel: true,
  checkboxColumn: true,
};

const ServiceAvailabilityPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "serviceName",
      Header: "service_availability_service",
      accessor: "serviceName",
      Cell: ({ row }) =>
        row.canExpand ? (
          <span
            {...row.getToggleRowExpandedProps({
              style: { paddingLeft: `${row.depth * 2}rem` },
            })}
          >
            {row.isExpanded ? (
              <span className="d-flex align-items-center">
                <i
                  className="fas fa-caret-down mr-2"
                  style={{ fontSize: "20px" }}
                />
                {row.original.serviceName}
              </span>
            ) : (
              <span className="d-flex align-items-center">
                <i
                  className="fas fa-caret-right mr-2"
                  style={{ fontSize: "20px" }}
                />
                {row.original.serviceName}
              </span>
            )}
          </span>
        ) : null,
    },
    {
      id: "name",
      Header: "service_availability_service_points",
      accessor: "name",
    },
    {
      id: "workingSchedule.name",
      Header: "service_availability_service_working_schedule",
      accessor: "workingSchedule.name",
    },
    {
      id: "expectedOperationTime",
      Header: "service_availability_expected_operation_time",
      accessor: "expectedOperationTime",
    },
    {
      id: "actualOperationTime",
      Header: "service_availability_actual_operation_time",
      accessor: "actualOperationTime",
    },
    {
      id: "uptime",
      Header: "service_availability_uptime",
      accessor: "uptime",
    },
  ];

  //Defualt states initializations
  const toolbarChild = useRef();
  const csvLinkRef = useRef();
  const excelLinkRef = useRef();
  const [headerExport, setHeaderExport] = useState([]);
  const [headers, setHeaders] = useState(ColumnHeaders);
  const [collapseState, setCollapseState] = useState(false);
  const [exportType, setExportType] = useState(EXPORT_TYPES.PDF);
  const [excelDownloadData, setexcelDownloadData] = useState([]);
  const [gridState] = React.useState(defaultGridState);
  const [exportOption, setExportOption] = useState(EXPORT_OPTIONS.GRID_DATA);
  const [defaultParameters, setDefaultParameters] = useState(
    defaultFilterParameters
  );
  const [serviceUptimePerDayTabActive, setServiceUptimePerDayTabActive] =
    useState(false);
  const [
    servicePointServiceUptimePerDayTabActive,
    setServicePointServiceUptimePerDayTabActive,
  ] = useState(false);
  const [serviceId, setServiceId] = useState("");
  const [servicePointId, setServicePointId] = useState("");

  const [activeTab, setActiveTab] = useState("serviceAvailabilityTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab("serviceAvailabilityTab");
      props.setServiceUptimePerDay([]);
      props.setServicePointServiceUptimePerDay([]);
      setServiceUptimePerDayTabActive(false);
      setServicePointServiceUptimePerDayTabActive(false);
      setServiceId("");
      setServicePointId("");
    }
  };

  //Used to toggle Collapse of Filter Component
  const toggleCollapse = (flag) =>
    setCollapseState(flag !== undefined ? flag : !collapseState);

  //You can Extract any data OR Function that this component receive as PROPS
  const {
    rowData,
    isExportModalCloseValue,
    serviceAvailability: { items, total, allItemsForExport },
  } = props;

  // Used to Save New Table Column ORDER and VISIBILITY on server
  // and update the current table state.
  const setColumnPreferences = (visibleColumns, changeOrder = false) => {
    setColumnPreferencesUtility(
      props.screenPreferences,
      SERVICE_AVAILABILITY_ID,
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
    props.getAllServices();
    props.getAllOrganizations();
    props.getAllServicePoints();
    props.getAllServiceGroups();

    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      SERVICE_AVAILABILITY_ID,
      ColumnHeaders,
      setHeaders
    );
    //eslint-disable-next-line
  }, []);

  //Used to Get data from server according to new filter applied.
  const filter = (data) => {
    if (data) {
      setDefaultParameters(data);
      props.getAllItems(data);
    } else {
      setDefaultParameters(defaultFilterParameters);
      props.getAllItems(defaultFilterParameters);
    }
    toggleTab();
    //Closed filter collapse after filter is applied.
    if (data) toggleCollapse();
    else toggleCollapse(false);
  };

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
    toolbarChild.current.closeExportModal();
  };

  //Used to export CSV
  const exportCSV = () => {
    setTimeout(() => {
      csvLinkRef.current.link.click();
    }, 1000);
    toolbarChild.current.closeExportModal();
  };

  const updatedRecord = (items) => {
    let updatedItems = [];
    // eslint-disable-next-line
    items.map((item) => {
      updatedItems.push({ ...item });
      if (item.subRows.length > 0) {
        item.subRows.map((subRow) => updatedItems.push({ ...subRow }));
      }
    });
    return updatedItems;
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
        props.getAllItemsForExport(defaultParameters);
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(defaultParameters);
        } else if (selectedRows.length > 0) {
          setexcelDownloadData(updatedRecord(selectedRows));
          exportExcel();
        }
      }
    }
    //CSV case
    else if (exportType === EXPORT_TYPES.CSV) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        setexcelDownloadData(updatedRecord(items));
        exportCSV();
        //All data
      } else if (exportOption === EXPORT_OPTIONS.ALL_DATA) {
        props.getAllItemsForExport(defaultParameters);
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(defaultParameters);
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
        props.getAllItemsForExport(defaultParameters);
        //Selected rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(defaultParameters);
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
          exportOption === EXPORT_OPTIONS.GRID_DATA)
      ) {
        setexcelDownloadData(updatedRecord([...allItemsForExport]));
        exportExcel();
      } else if (
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.GRID_DATA)
      ) {
        exportPdf(updatedRecord([...allItemsForExport]));
      } else if (
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.GRID_DATA)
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
      if (rowData.serviceId) {
        setServiceId(rowData.serviceId);
        setServiceUptimePerDayTabActive(true);
        setActiveTab("serviceUptimePerDayTab");
      }
      if (rowData.id) {
        setServicePointId(rowData.id);
        setServicePointServiceUptimePerDayTabActive(true);
        setActiveTab("servicePointServiceUptimePerDayTab");
      }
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
            componentTitle={"service_availability"}
          />
        </Col>
        <Col lg={9}>
          <Toolbar
            total={total}
            ref={toolbarChild}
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
              <ServiceAvailabilityFilter
                filter={filter}
                headers={headers}
                defaultParameters={defaultParameters}
                setDefaultParameters={setDefaultParameters}
                serviceId={serviceId}
                servicePointId={servicePointId}
              />
              <hr />
            </Collapse>
          </div>
        </Col>
      </Row>
      <FilterBanner />
      <SelectAllBanner
        currentPageItemCount={props.serviceAvailability.itemCountInCurrentPage}
        total={props.serviceAvailability.total}
      />
      <Row>
        <Col md={12} lg={12}>
          <div className="tabs__background">
            <div className="tabs_border_top">
              <Nav tabs>
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "serviceAvailabilityTab",
                    })}
                    onClick={() => toggleTab()}
                  >
                    {t("service_availability")}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_disabled">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "serviceUptimePerDayTab",
                      disabled: !serviceUptimePerDayTabActive,
                    })}
                  >
                    {t("service_uptime_per_day")}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_disabled">
                  <NavLink
                    className={classnames123({
                      active:
                        activeTab === "servicePointServiceUptimePerDayTab",
                      disabled: !servicePointServiceUptimePerDayTabActive,
                    })}
                  >
                    {t("service_point_service_uptime_per_day")}
                  </NavLink>
                </NavItem>
              </Nav>
              <TabContent activeTab={activeTab}>
                <TabPane tabId="serviceAvailabilityTab" className="pt-0">
                  <div className="tab__without__pagination">
                    <Protect
                      itemType={SCREEN_ELEMENT_TYPES.TABLE}
                      itemName="grid"
                    >
                      <ExpandedReactTable
                        items={items}
                        headers={[...headers]}
                        screenConfiguration={screenConfiguration}
                      />
                    </Protect>
                  </div>
                </TabPane>
                <TabPane tabId="serviceUptimePerDayTab">
                  <div className="tab__without__pagination">
                    {spinner(SERVICE_AVAILABILITY_SERVICE_UPTIME_PER_DAY) >
                    -1 ? (
                      <div className="tab__spinner">
                        <div className="spinner">
                          <LoadingIcon />
                        </div>
                      </div>
                    ) : (
                      <ServiceUptimePerDayTab
                        serviceUptimePerDay={
                          props.serviceAvailability.serviceUptimePerDay
                        }
                      />
                    )}
                  </div>
                </TabPane>
                <TabPane tabId="servicePointServiceUptimePerDayTab">
                  <div className="tab__without__pagination">
                    {spinner(
                      SERVICE_AVAILABILITY_SERVICE_POINT_SERVICE_UPTIME_PER_DAY
                    ) > -1 ? (
                      <div className="tab__spinner">
                        <div className="spinner">
                          <LoadingIcon />
                        </div>
                      </div>
                    ) : (
                      <ServicePointServiceUptimePerDayTab
                        servicePointServiceUptimePerDay={
                          props.serviceAvailability
                            .servicePointServiceUptimePerDay
                        }
                      />
                    )}
                  </div>
                </TabPane>
              </TabContent>
            </div>
          </div>
        </Col>
      </Row>
      <ExcelLink
        data={excelDownloadData}
        headers={headerExport}
        filename={`${fileName(componentName)}`}
        exportRef={excelLinkRef}
        target="_blank"
      />
      <CSVLink
        data={excelDownloadData}
        headers={headerExport}
        filename={`${fileName(componentName)}.csv`}
        className="hidden"
        ref={csvLinkRef}
        target="_blank"
      />
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rowData: state.system.rowData,
  userId: state.authentication.userId,
  spinnerActions: state.system.spinnerActions,
  serviceAvailability: state.serviceAvailability,
  filterExpression: state.system.filterExpression,
  screenPreferences: state.system.columnPreferences,
  everythingSelected: state.system.everythingSelected,
  isExportModalCloseValue: state.system.isExportModalClose,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  resetAllExportItems: () =>
    dispatch(serviceAvailabilityActions.resetAllExportItems()),
  getAllItems: (data) => dispatch(serviceAvailabilityActions.getAllItems(data)),
  getAllItemsForExport: (data) =>
    dispatch(serviceAvailabilityActions.getAllItemsForExport(data)),
  getAllOrganizations: () =>
    dispatch(serviceAvailabilityActions.getAllOrganizations()),
  getAllServicePoints: () =>
    dispatch(serviceAvailabilityActions.getAllServicePoints()),
  getAllServiceGroups: () =>
    dispatch(serviceAvailabilityActions.getAllServiceGroups()),
  getAllServices: () => dispatch(serviceAvailabilityActions.getAllServices()),

  setServiceUptimePerDay: (data) =>
    dispatch(serviceAvailabilityActions.setServiceUptimePerDay(data)),
  setServicePointServiceUptimePerDay: (data) =>
    dispatch(
      serviceAvailabilityActions.setServicePointServiceUptimePerDay(data)
    ),
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
  setExportAudit: (data) => dispatch(systemActions.setExportAudit(data)),
  isExportModalClose: (flag) =>
    dispatch(systemActions.isExportModalClose(flag)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ServiceAvailabilityPage);
