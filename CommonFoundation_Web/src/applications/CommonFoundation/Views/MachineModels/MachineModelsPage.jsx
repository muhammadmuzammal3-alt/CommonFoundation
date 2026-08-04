import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import MachineModelsForm from "./MachineModelsForm";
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
import { filterTypesConstant, machineModelsConstants } from "../../Constants";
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
  vendorsActions,
  machineModelsActions,
  machineFamiliesActions,
  peripheralsActions,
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

const componentName = "MachineModels";

const { MACHINE_MODELS_SCREEN_ID } = SCREENS_IDS;
const { COMPONENT_NAME } = machineModelsConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

//Default grid state of Table when we comes on screen.
const defaultGridState = {
  index: 1,
  pageSize: 10,
  sortBy: null,
  filterExpression: null,
};

const defaultFormState = {
  name: "",
  code: "",
  machineFamily: null,
  image: [],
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
  checkboxColumn: true,
  serverSideSorting: true,
};

const MachineModelsPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "name",
      Header: "machine_models_name",
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "code",
      Header: "machine_models_code",
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "machineFamily.name",
      Header: "machine_families",
      accessor: "machineFamily.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "machineFamily.vendor.name",
      Header: "vendors_manufactured_by",
      accessor: "machineFamily.vendor.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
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

  const [activeTab, setActiveTab] = useState("machineModelTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
      setFormModal(false);
      setTab(false);
      props.setFormState({});
    }
    setmodel(defaultFormState); //Used to empty screen modal form fields.
  };

  const toggle = (flag) => {
    if (flag) {
      props.setMachineModelPeripherals([]);
      props.setFormState(defaultFormState);
      if (formModal) {
        setActiveTab("machineModelDetailsTab");
      }
      setTab(true);
    }
    if (!formModal) setActiveTab("machineModelDetailsTab");
    setFormModal(!formModal); //Used to toggle Modal Form of screen.
    props.resetAllImages();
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
    machineModels: {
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
      MACHINE_MODELS_SCREEN_ID,
      props.userId,
      visibleColumns,
      ColumnHeaders,
      changeOrder,
      setHeaderExport,
      setHeaders
    );
  };

  useEffect(() => {
    props.getAllVendors();
    props.getAllPeripherals();
    props.getAllMachineFamilies();

    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      MACHINE_MODELS_SCREEN_ID,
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
        vendor: item.machineFamily.vendor.name,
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
    headers.forEach((h) => {
      if (h.Header === "vendors_manufactured_by")
        exportArr.push({ label: t(h.Header), key: "vendor" });
      else exportArr.push({ label: t(h.Header), key: h.accessor });
    });
    setHeaderExport(exportArr);
    //eslint-disable-next-line
  }, [headers]);

  //Used to close Form  Modal automatically on successfully submit.
  useEffect(() => {
    if (!isModalFormVisibleValue) {
      toggle();
      setTab(false);
      setActiveTab("machineModelTab");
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
            componentTitle={"machine_models"}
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
        <Col md={12} lg={12}>
          <div className="tabs__background">
            <div className="tabs_border_top">
              <Nav tabs className="mb-2">
                <NavItem className="cursor_pointer">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "machineModelTab",
                    })}
                    onClick={() => {
                      toggleTab("machineModelTab");
                      resetModel();
                    }}
                  >
                    {t("machine_model")}
                  </NavLink>
                </NavItem>
                <NavItem className="cursor_disabled">
                  <NavLink
                    className={classnames123({
                      active: activeTab === "machineModelDetailsTab",
                      disabled: !formModal,
                    })}
                  >
                    {!tab
                      ? t("machine_model_details")
                      : headerTitle(
                          "machine_model_details",
                          model.name,
                          model.id,
                          model.disabled
                        )}
                  </NavLink>
                </NavItem>
              </Nav>
              <TabContent activeTab={activeTab}>
                <TabPane tabId="machineModelTab">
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
                <TabPane tabId="machineModelDetailsTab">
                  <div className="vertical__tab_height">
                    <MachineModelsForm
                      model={model}
                      toggle={toggle}
                      gridState={gridState}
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
    machineModels: state.machineModels,
    filterExpression: state.system.filterExpression,
    screenPreferences: state.system.columnPreferences,
    everythingSelected: state.system.everythingSelected,
    isModalFormVisibleValue: state.system.isModalFormVisibleValue,
    isExportModalCloseValue: state.system.isExportModalClose,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    deleteMultiItems: (data, gridState) =>
      dispatch(machineModelsActions.deleteMultiItems(data, gridState)),
    deleteAllSelectedItems: (data, regrex) =>
      dispatch(machineModelsActions.deleteAllSelectedItems(data, regrex)),
    resetAllExportItems: () =>
      dispatch(machineModelsActions.resetAllExportItems()),
    getAllItems: (pageSize, pageIndex, sortBy, expression) =>
      dispatch(
        machineModelsActions.getAllItems(
          pageSize,
          pageIndex,
          sortBy,
          expression
        )
      ),
    getAllItemsForExport: (pageSize, pageIndex, sortBy, filterExpression) =>
      dispatch(
        machineModelsActions.getAllItemsForExport(
          pageSize,
          pageIndex,
          sortBy,
          filterExpression
        )
      ),
    resetAllImages: () => dispatch(machineModelsActions.resetAllImages()),
    setMachineModelPeripherals: (data) =>
      dispatch(machineModelsActions.setMachineModelPeripherals(data)),

    getAllVendors: () => dispatch(vendorsActions.getAllVendors()),
    getAllMachineFamilies: () =>
      dispatch(machineFamiliesActions.getAllMachineFamilies()),
    getAllPeripherals: () => dispatch(peripheralsActions.getAllPeripherals()),

    setFormState: (data) => dispatch(machineModelsActions.setFormState(data)),
    setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
    setExportAudit: (data) => dispatch(systemActions.setExportAudit(data)),
    isModalFormVisible: (flag) =>
      dispatch(systemActions.isModalFormVisible(flag)),
    isExportModalClose: (flag) =>
      dispatch(systemActions.isExportModalClose(flag)),
  };
};

//mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(MachineModelsPage);
