import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Collapse } from "reactstrap";
import { filterTypesConstant, alertsHistoryConstants } from "../../Constants";
import {
  fileName,
  updateObject,
  exportPdfUtility,
  allSharedComponents,
  setColumnPreferencesUtility,
  initialColumnPreferencesUtility,
  UTCToDateTimeFormatAudit,
} from "../../../../shared";
import {
  SCREENS_IDS,
  EXPORT_TYPES,
  GENERIC_CRUD,
  EXPORT_OPTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../system";
import {
  systemActions,
  alertsHistoryActions,
  globalMessagesActions,
  alertTemplatesActions,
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

const componentName = "AlertsHistory";

const { ALERTS_HISTORY_SCREEN_ID } = SCREENS_IDS;
const { COMPONENT_NAME } = alertsHistoryConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

//Default grid state of Table when we comes on screen.
const defaultGridState = {
  index: 1,
  pageSize: 10,
  sortBy: null,
  filterExpression: null,
};

// You can specify screen configuration here,
// Means which functionality you need to have on this screen.
const screenConfiguration = {
  edit: false,
  addNew: false,
  delete: false,
  filter: true,
  exportCsv: true,
  exportPdf: true,
  pagination: true,
  exportExcel: true,
  checkboxColumn: false,
  serverSideSorting: true,
  actionEdit: false,
};

const AlertsHistoryPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "alertWasSentUtc",
      Header: "alerts_history_datetime",
      accessor: "alertWasSentUtc",
      type: filterTypesConstant.DATE,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (value ? UTCToDateTimeFormatAudit(value) : ""),
    },
    {
      id: "alert.description",
      Header: "alerts_history_description",
      accessor: "alert.description",
      type: filterTypesConstant.TEXT,
    },
    {
      id: "globalMessage.description",
      Header: "alerts_history_message_trigger",
      accessor: "globalMessage.description",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
      Cell: ({ value }) => (value ? t(value) : ""),
    },
    {
      id: "alertType.name",
      Header: "alerts_history_type",
      accessor: "alertType.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "communicationChannel.name",
      Header: "alerts_history_channel",
      accessor: "communicationChannel.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "servicePoint",
      Header: "alerts_history_service_point",
      accessor: "servicePoint",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "alertHistoryStatus.name",
      Header: "alerts_history_status",
      accessor: "alertHistoryStatus.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
  ];

  //Defualt states initializations
  const excelLinkRef = useRef();
  const csvLinkRef = useRef();
  const toolbarChild = useRef();
  const [headerExport, setHeaderExport] = useState([]);
  const [headers, setHeaders] = useState(ColumnHeaders);
  const [collapseState, setCollapseState] = useState(false);
  const [exportType, setExportType] = useState(EXPORT_TYPES.PDF);
  const [excelDownloadData, setexcelDownloadData] = useState([]);
  const [gridState, setgridState] = React.useState(defaultGridState);
  const [exportOption, setExportOption] = useState(EXPORT_OPTIONS.GRID_DATA);

  //Used to toggle Collapse of Filter Component
  const toggleCollapse = (flag) =>
    setCollapseState(flag !== undefined ? flag : !collapseState);

  //You can Extract any data OR Function that this component receive as PROPS
  const {
    rowData,
    isExportModalCloseValue,
    alertsHistory: {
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
      ALERTS_HISTORY_SCREEN_ID,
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
    props.getAllStatus();
    props.getAllGlobalMessages();
    props.getAllCommunicationChannel();

    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      ALERTS_HISTORY_SCREEN_ID,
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
        globalMessage: {
          ...item.globalMessage,
          description: t(item.globalMessage.description),
        },
        alertWasSentUtc: item.alertWasSentUtc
          ? UTCToDateTimeFormatAudit(item.alertWasSentUtc)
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
    else if (exportType === EXPORT_TYPES.CSV) {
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
            componentTitle={"alerts_history"}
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
              <FilterPlugin headers={[...headers]} filter={filter} />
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
          <Protect itemType={SCREEN_ELEMENT_TYPES.TABLE} itemName="grid">
            <ReactDataTable
              items={items}
              total={total}
              fetchData={fetchData}
              headers={[...headers]}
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
        ref={csvLinkRef}
        data={excelDownloadData}
        headers={headerExport}
        filename={`${fileName(componentName)}.csv`}
        className="hidden"
        target="_blank"
      />
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rowData: state.system.rowData,
  alertsHistory: state.alertsHistory,
  userId: state.authentication.userId,
  filterExpression: state.system.filterExpression,
  screenPreferences: state.system.columnPreferences,
  everythingSelected: state.system.everythingSelected,
  isExportModalCloseValue: state.system.isExportModalClose,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getAllItems: (pageSize, pageIndex, sortBy, expression) =>
    dispatch(
      alertsHistoryActions.getAllItems(pageSize, pageIndex, sortBy, expression)
    ),
  getAllItemsForExport: (pageSize, pageIndex, sortBy, filterExpression) =>
    dispatch(
      alertsHistoryActions.getAllItemsForExport(
        pageSize,
        pageIndex,
        sortBy,
        filterExpression
      )
    ),
  getAllGlobalMessages: () =>
    dispatch(globalMessagesActions.getAllGlobalMessages()),
  getAllCommunicationChannel: () =>
    dispatch(alertTemplatesActions.getAllCommunicationChannel()),
  getAllStatus: () => dispatch(alertsHistoryActions.getAllStatus()),

  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
  setExportAudit: (data) => dispatch(systemActions.setExportAudit(data)),
  resetAllExportItems: () => dispatch(systemActions.resetAllAuditItems()),
  isExportModalClose: (flag) =>
    dispatch(systemActions.isExportModalClose(flag)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(AlertsHistoryPage);
