import React, { useEffect, useRef, useState } from "react";
import { connect } from "react-redux";
import { CSVLink } from "react-csv";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Collapse, Badge } from "reactstrap";
import GlobalMessagesForm from "./GlobalMessagesForm";
import { globalMessagesConstants, filterTypesConstant } from "../../Constants";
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
  globalMessagesActions,
  globalMessagesCategoriesActions,
  downtimeMessagesListsActions,
  systemActions,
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

const componentName = "GlobalMessages";

const { GLOBAL_MESSAGES_SCREEN_ID } = SCREENS_IDS;
const { COMPONENT_NAME } = globalMessagesConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

//Default grid state of Table when we comes on screen.
const defaultGridState = {
  index: 1,
  pageSize: 10,
  sortBy: null,
  filterExpression: null,
  filterData: null,
};

//Default Form state of screen.
const defaultFormState = {
  globalCode: "",
  description: "",
  severityId: null,
  sourceId: null,
  colour: "",
  isActive: true,
  downtimeMessageCategory: null,
  downtimeCategorySetupId: null,
  globalCategory: null,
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

const GlobalMessagesPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  //These objects are the mapping of JSON, used by react table to show data.
  const ColumnHeaders = [
    {
      id: "globalCode",
      Header: "global_messages_code",
      accessor: "globalCode",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "description",
      Header: "global_messages_description",
      accessor: "description",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (t(value) !== "" ? t(value) : value),
    },
    {
      id: "severity.name",
      Header: "global_messages_severity",
      accessor: "severity.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,

      Cell: (props) => {
        const style = {
          paddingLeft: "20px",
          fontSize: "17px",
        };
        return props.cell.value === "Info" ? (
          <span style={style}>
            <i className="text-success fa fa-info-circle" />
          </span>
        ) : props.cell.value === "Error" ? (
          <span style={style}>
            <i className="text-danger fas fa-times-circle" />
          </span>
        ) : props.cell.value === "Warning" ? (
          <span style={style}>
            <i className="text-warning fa fa-exclamation-triangle" />
          </span>
        ) : null;
      },
    },
    {
      id: "source.name",
      Header: "global_messages_message_type",
      accessor: "source.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
    },
    {
      id: "globalCategory.description",
      Header: "global_categories",
      accessor: "globalCategory.description",
      type: filterTypesConstant.MODAL,
      relational: filterTypesConstant.NONRELATIONAL,
      Cell: ({ value }) => (value ? t(value) : ""),
    },
    {
      id: "colour.colourB",
      Header: "global_messages_color",
      accessor: "colour.colourB",
      type: filterTypesConstant.COLOR,
      relational: filterTypesConstant.RELATIONAL,
      Cell: (props) => {
        return props.cell.value ? (
          <Badge
            style={{
              backgroundColor: `#${props.cell.value}`,
              width: "50px",
              height: "10px",
              paddingLeft: "20px",
              display: "inline-flex",
            }}
          >
            <span></span>
          </Badge>
        ) : (
          t("no_color")
        );
      },
    },
    {
      id: "downtimeMessageCategory.shortDescription",
      Header: "downtime_category",
      accessor: "downtimeMessageCategory.shortDescription",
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
  const [isMultiEditEnabled, setIsMultiEditEnabled] = useState(false);

  const MultiEditFormState = (data) => {
    const items = data;
    let uniqueSeverity = [...new Set(items.map((key) => key.severity.id))];
    let uniqueColour = [...new Set(items.map((key) => key.colour.colourB))];
    let uniqueSource = [...new Set(items.map((key) => key.source.id))];
    let uniqueGlobalCategory = [
      ...new Set(items.map((key) => key.globalCategory.id)),
    ];

    const object = {
      severityId: uniqueSeverity.length === 1 ? uniqueSeverity[0] : null,
      sourceId: uniqueSource.length === 1 ? uniqueSource[0] : null,
      colour: {
        colourB: uniqueColour.length === 1 ? uniqueColour[0] : "",
      },
      isActive: true,
      globalCode: "",
      description: "",
      globalCategory: {
        id: uniqueGlobalCategory.length === 1 ? uniqueGlobalCategory[0] : null,
      },
    };
    return object;
  };

  const toggle = (flag) => {
    if (!flag) {
      setIsMultiEditEnabled(false);
    }
    props.updateTreeInRedux([]);
    setFormModal(flag); //Used to toggle Modal Form of screen.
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
    globalMessages: {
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
      GLOBAL_MESSAGES_SCREEN_ID,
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
    props.getAllGlobalCategories();
    props.getTreeData();
    props.getAllColours();
    props.getAllDowntimeMessagesList();

    // Set Initial Table Preferences
    initialColumnPreferencesUtility(
      props.screenPreferences,
      GLOBAL_MESSAGES_SCREEN_ID,
      ColumnHeaders,
      setHeaders
    );
    //eslint-disable-next-line
  }, []);

  //Used to Get data from server according to new filter applied.
  const filter = (expression, filterData) => {
    setgridState(
      updateObject(gridState, {
        filterExpression: expression,
        filterData: filterData,
      })
    );
    props.getAllItems(
      gridState.pageSize,
      defaultGridState.index,
      gridState.sortBy,
      expression,
      filterData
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
    } else if (action === GLOBAL_TABLE_ACTIONS.MULTI_EDIT) {
      //Multi-Edit Case
      setIsMultiEditEnabled(true);
      setmodel(MultiEditFormState(data));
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

      props.getAllItems(
        pageSize,
        index,
        sortBy,
        gridState.filterExpression,
        gridState.filterData
      );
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
        description: t(item.description),
        globalCategory: {
          ...item.globalCategory,
          description: t(item.globalCategory.description),
        },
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
          gridState.filterExpression,
          gridState.filterData
        );
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(
            total,
            defaultGridState.index,
            gridState.sortBy,
            gridState.filterExpression,
            gridState.filterData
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
          gridState.filterExpression,
          gridState.filterData
        );
        //Selected Rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(
            total,
            defaultGridState.index,
            gridState.sortBy,
            gridState.filterExpression,
            gridState.filterData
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
          gridState.filterExpression,
          gridState.filterData
        );
        //Selected rows
      } else if (exportOption === EXPORT_OPTIONS.SELECTED_ROWS) {
        if (props.everythingSelected) {
          props.getAllItemsForExport(
            total,
            defaultGridState.index,
            gridState.sortBy,
            gridState.filterExpression,
            gridState.filterData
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
      toggle(false);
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
            componentTitle={"global_messages"}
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
            "global_messages",
            t(model.description),
            model.id,
            model.disabled,
            isMultiEditEnabled
          )}
        >
          <GlobalMessagesForm
            model={model}
            isMultiEditEnabled={isMultiEditEnabled}
            gridState={gridState}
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
  rowData: state.system.rowData,
  userId: state.authentication.userId,
  globalMessages: state.globalMessages,
  filterExpression: state.system.filterExpression,
  screenPreferences: state.system.columnPreferences,
  everythingSelected: state.system.everythingSelected,
  isModalFormVisibleValue: state.system.isModalFormVisibleValue,
  isExportModalCloseValue: state.system.isExportModalClose,
});

// Mapping the component's props to the related actions

const mapDispatchToProps = (dispatch) => ({
  deleteMultiItems: (data, gridState) =>
    dispatch(globalMessagesActions.deleteMultiItems(data, gridState)),
  deleteAllSelectedItems: (data, regrex) =>
    dispatch(globalMessagesActions.deleteAllSelectedItems(data, regrex)),
  resetAllExportItems: () =>
    dispatch(globalMessagesActions.resetAllExportItems()),
  getAllItems: (pageSize, pageIndex, sortBy, expression, filterData) =>
    dispatch(
      globalMessagesActions.getAllItems(
        pageSize,
        pageIndex,
        sortBy,
        expression,
        filterData
      )
    ),
  getAllItemsForExport: (
    pageSize,
    pageIndex,
    sortBy,
    filterExpression,
    filterData
  ) =>
    dispatch(
      globalMessagesActions.getAllItemsForExport(
        pageSize,
        pageIndex,
        sortBy,
        filterExpression,
        filterData
      )
    ),
  getAllGlobalCategories: () =>
    dispatch(globalMessagesCategoriesActions.getAllGlobalCategories()),
  getTreeData: () => dispatch(globalMessagesCategoriesActions.getTreeData()),
  getAllColours: () => dispatch(globalMessagesActions.getAllColours()),
  getAllDowntimeMessagesList: () =>
    dispatch(downtimeMessagesListsActions.getAllDowntimeMessagesList()),
  updateTreeInRedux: (data) =>
    dispatch(downtimeMessagesListsActions.updateTreeInRedux(data)),
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
  setExportAudit: (data) => dispatch(systemActions.setExportAudit(data)),
  isModalFormVisible: (flag) =>
    dispatch(systemActions.isModalFormVisible(flag)),
  isExportModalClose: (flag) =>
    dispatch(systemActions.isExportModalClose(flag)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(GlobalMessagesPage);
