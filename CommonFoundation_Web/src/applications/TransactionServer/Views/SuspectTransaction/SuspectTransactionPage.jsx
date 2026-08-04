import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Collapse } from "reactstrap";
import SuspectTransactionFilter from "./SuspectTransactionFilter";
import {
  filterTypesConstant,
  filterTypesOPTIONSConstant,
  suspectTransactionConstants,
  suspectTransactionsFilterConstants,
} from "../../Constants";
import {
  fileName,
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
import { suspectTransactionActions, systemActions } from "../../Redux/Actions";

//You can extract any shared component needed from here.
const {
  Toolbar,
  Protect,
  ScreenTitle,
  FilterBanner,
  ReactDataTable,
  SelectAllBanner,
  ExcelLink,
} = allSharedComponents;

const componentName = "SuspectTransaction";

const { SUSPECT_TRANSACTION_SCREEN_ID } = SCREENS_IDS;
const { COMPONENT_NAME } = suspectTransactionConstants;
const { SUSPECT } = suspectTransactionsFilterConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

//Default grid state of Table when we comes on screen.
const defaultGridState = {
  index: 1,
  pageSize: 10,
  sortBy: null,
  filterExpression: null,
};

//Default Filter Parameters.
const currentDate = new Date().toISOString().slice(0, 10);

const defaultFilterParameters = {
  date: filterTypesOPTIONSConstant.TODAY,
  fromDate: currentDate,
  toDate: currentDate,
  status: SUSPECT,
};

// You can specify screen configuration here,
// Means which functionality you need to have on this screen.
const screenConfiguration = {
  edit: false,
  addNew: false,
  delete: false,
  filter: true,
  exportCsv: false,
  exportPdf: true,
  pagination: false,
  exportExcel: true,
  isSorting: false,
  repostAction: true,
  checkboxColumn: true,
  serverSideSorting: false,
  manuallyCloseAction: true,
};

const SuspectTransactionPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "branch",
      Header: "suspect_transactions_branch",
      accessor: "branch",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "apsNumber",
      Header: "suspect_transactions_aps_number",
      accessor: "apsNumber",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "terminalName",
      Header: "suspect_transactions_terminal_name",
      accessor: "terminalName",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "dateAndTime",
      Header: "suspect_transactions_date_and_time",
      accessor: "dateAndTime",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "product",
      Header: "suspect_transactions_product",
      accessor: "product",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "amount",
      Header: "suspect_transactions_amount",
      accessor: "amount",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "phoneNumber",
      Header: "suspect_transactions_phone_number",
      accessor: "phoneNumber",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "accountNumber",
      Header: "suspect_transactions_account_number",
      accessor: "accountNumber",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "serialNumber",
      Header: "suspect_transactions_serial_number",
      accessor: "serialNumber",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "filler2",
      Header: "suspect_transactions_filler2",
      accessor: "filler2",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "paymentMethod",
      Header: "suspect_transactions_payment_method",
      accessor: "paymentMethod",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
  ];

  const getCellProps = (cellInfo) => {
    return {
      style: {
        "text-align": cellInfo.column.Header === "amount" ? "left" : "left",
      },
    };
  };

  //Defualt states initializations
  const csvLinkRef = useRef();
  const toolbarChild = useRef();
  const excelLinkRef = useRef();
  const [headerExport, setHeaderExport] = useState([]);
  const [headers, setHeaders] = useState(ColumnHeaders);
  const [collapseState, setCollapseState] = useState(false);
  const [exportType, setExportType] = useState(EXPORT_TYPES.PDF);
  const [excelDownloadData, setexcelDownloadData] = useState([]);
  const [gridState, setgridState] = React.useState(defaultGridState);
  const [exportOption, setExportOption] = useState(EXPORT_OPTIONS.GRID_DATA);
  const [defaultParameters, setDefaultParameters] = useState(
    defaultFilterParameters
  );

  //Used to toggle Collapse of Filter Component
  const toggleCollapse = (flag) =>
    setCollapseState(flag !== undefined ? flag : !collapseState);

  //You can Extract any data OR Function that this component receive as PROPS
  const {
    rowData,
    isExportModalCloseValue,
    suspectTransaction: { items, numberOfPages, total, allItemsForExport },
  } = props;

  // Used to Save New Table Column ORDER and VISIBILITY on server
  // and update the current table state.
  const setColumnPreferences = (visibleColumns, changeOrder = false) => {
    setColumnPreferencesUtility(
      props.screenPreferences,
      SUSPECT_TRANSACTION_SCREEN_ID,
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
    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      SUSPECT_TRANSACTION_SCREEN_ID,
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

    //Closed filter collapse after filter is applied.
    if (data) toggleCollapse();
    else toggleCollapse(false);
  };

  //Used in Toolbar in order to handle REPOST and MANUALLY CLOSED actions.
  const getColumnData = (data, currentAction, actionType) => {
    if (actionType === GLOBAL_TABLE_ACTIONS.SCREEN_ACTIONS) {
      if (currentAction === "Reposted") {
        props.repostTransactions(
          data,
          props.allRowsCheckBoxToggler,
          defaultParameters
        );
      } else {
        props.closeTransactionsManually(
          data,
          props.allRowsCheckBoxToggler,
          defaultParameters
        );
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

      props.getAllItems(defaultParameters);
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
    toolbarChild.current.closeExportModal();
  };

  //Used to export CSV
  const exportCSV = () => {
    setTimeout(() => {
      csvLinkRef.current.link.click();
    }, 1000);
    toolbarChild.current.closeExportModal();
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
        props.getAllItemsForExport(defaultParameters);
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(defaultParameters);
        } else if (selectedRows.length > 0) {
          setexcelDownloadData(selectedRows);
          exportExcel();
        }
      }
    }
    //CSV case
    else if (exportType === EXPORT_TYPES.CSV) {
      //Grid data
      if (exportOption === EXPORT_OPTIONS.GRID_DATA) {
        setexcelDownloadData(items);
        exportCSV();
        //All data
      } else if (exportOption === EXPORT_OPTIONS.ALL_DATA) {
        props.getAllItemsForExport(defaultParameters);
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(defaultParameters);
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
        props.getAllItemsForExport(defaultParameters);
        //Selected rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(defaultParameters);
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
          exportOption === EXPORT_OPTIONS.GRID_DATA)
      ) {
        setexcelDownloadData([...allItemsForExport]);
        exportExcel();
      } else if (
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.PDF &&
          exportOption === EXPORT_OPTIONS.GRID_DATA)
      ) {
        exportPdf([...allItemsForExport]);
      } else if (
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.ALL_DATA) ||
        (exportType === EXPORT_TYPES.CSV &&
          exportOption === EXPORT_OPTIONS.GRID_DATA)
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
            componentTitle={"suspect_transactions"}
          />
        </Col>
        <Col lg={9}>
          <Toolbar
            total={total}
            ref={toolbarChild}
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
              <SuspectTransactionFilter
                filter={filter}
                defaultParameters={defaultParameters}
                setDefaultParameters={setDefaultParameters}
              />
              <hr />
            </Collapse>
          </div>
        </Col>
      </Row>
      <FilterBanner />
      <SelectAllBanner
        total={props.suspectTransaction.total}
        currentPageItemCount={props.suspectTransaction.itemCountInCurrentPage}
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
              getCellProps={getCellProps}
              screenConfiguration={screenConfiguration}
              setColumnPreferences={setColumnPreferences}
            />
          </Protect>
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
  suspectTransaction: state.suspectTransaction,
  filterExpression: state.system.filterExpression,
  screenPreferences: state.system.columnPreferences,
  everythingSelected: state.system.everythingSelected,
  allRowsCheckBoxToggler: state.system.allRowsToggler,
  isExportModalCloseValue: state.system.isExportModalClose,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  resetAllExportItems: () =>
    dispatch(suspectTransactionActions.resetAllExportItems()),
  getAllItems: (data) => dispatch(suspectTransactionActions.getAllItems(data)),
  getAllItemsForExport: (data) =>
    dispatch(suspectTransactionActions.getAllItemsForExport(data)),
  repostTransactions: (data, toggleFunctions, defaultParameters) =>
    dispatch(
      suspectTransactionActions.repostTransactions(
        data,
        toggleFunctions,
        defaultParameters
      )
    ),
  closeTransactionsManually: (data, toggleFunctions, defaultParameters) =>
    dispatch(
      suspectTransactionActions.closeTransactionsManually(
        data,
        toggleFunctions,
        defaultParameters
      )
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
)(SuspectTransactionPage);
