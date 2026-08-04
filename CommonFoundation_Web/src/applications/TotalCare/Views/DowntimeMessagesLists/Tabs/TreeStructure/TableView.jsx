import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Button, ButtonGroup } from "reactstrap";
import { toast } from "react-toastify";
import LoadingIcon from "mdi-react/LoadingIcon";
import { TreeTable, TreeState } from "cp-react-tree-table";
import { allSharedComponents, customToast } from "../../../../../../shared";
import { downtimeMessagesListsActions } from "../../../../Redux/Actions";
import { ConvertingJsonToRequiredFormat } from "./ConvertingJsonToRequiredFormat";
import { downtimeMessagesListsConstants } from "../../../../Constants";

//You can extract any shared component needed from here.
const { AlertModal, DragableModal, SelectableTree } = allSharedComponents;

const { COMPONENT_NAME, DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA } =
  downtimeMessagesListsConstants;

const TableView = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const {
    tableTreeData,
    selectedRow,
    changeCategory,
    deleteGlobalMessage,
    downtimeMessagesListsId,
  } = props;

  const [treeValue, setTreeValue] = useState(TreeState.create([]));
  const [selectedItem, setSelectedItem] = useState({});

  const [selectedNodes, setSelectedNodes] = useState([]);
  const [selectableTree, setSelectableTree] = useState([]);
  const [categoriesTreeModal, setCategoriesTreeModal] = useState(false);
  const categoriesTreeModalToggle = () => {
    setCategoriesTreeModal(!categoriesTreeModal); //Used to toggle Import Date Modal.
  };

  const [deleteModal, setDeleteModal] = useState(false);
  const toggleDeleteModal = () => {
    setDeleteModal((prevState) => !prevState);
  };

  const deleteMessage = () => {
    deleteGlobalMessage(selectedItem.id, downtimeMessagesListsId);
    toggleDeleteModal();
  };

  const changeCategoryHanlder = () => {
    if (selectedNodes && selectedNodes.length > 0) {
      changeCategory(
        {
          downtimeCategorySetupId: selectedNodes[0].id,
          globalMessageId: selectedItem.id,
        },
        downtimeMessagesListsId
      );
      categoriesTreeModalToggle(false);
      setSelectedNodes([]);
    } else {
      customToast("Please select a node.", toast.TYPE.ERROR);
    }
  };

  const handleOnChange = (newValue) => {
    setTreeValue(newValue);
  };

  const handleOnExpandAll = () => {
    if (treeValue.hasData) {
      setTreeValue(TreeState.expandAll(treeValue));
    }
  };

  const handleOnCollapseAll = () => {
    if (treeValue.hasData) {
      setTreeValue(TreeState.collapseAll(treeValue));
    }
  };

  const renderHeaderCell = (name) => {
    return () => {
      return <span>{t(name)}</span>;
    };
  };

  const renderIndexCell = (row) => {
    return (
      <div style={{ paddingLeft: row.metadata.depth * 15 + "px" }}>
        <button
          className={`toggle-button ${row.$state.isExpanded ? "expanded" : ""}`}
          onClick={row.toggleChildren}
          disabled={!row.metadata.hasChildren}
        >
          <span>{t(row.data.description)}</span>
        </button>
      </div>
    );
  };

  const renderMessageCodeCell = (row) => {
    return <span>{row.data.messageCode}</span>;
  };

  const renderMessageCell = (row) => {
    return <span>{t(row.data.message)}</span>;
  };

  const renderSelectionCell = (row) => {
    return (
      <>
        {!row.metadata.hasChildren &&
        row.data.isGlobalMessages !== undefined &&
        !row.data.isGlobalMessages ? (
          <button
            type="button"
            className="cursor_pointer table-action-btn disabled_cursor p-0 mr-2"
            onClick={() => selectedRow(row.data.id)}
            disabled={props.model.disabled}
          >
            <span style={{ color: "green" }}>
              <i className="fas fa-plus mr-1" />
            </span>
          </button>
        ) : row.data.isGlobalMessages !== undefined &&
          row.data.isGlobalMessages ? (
          <div style={{ display: "flex" }}>
            <button
              type="button"
              className="cursor_pointer table-action-btn disabled_cursor p-0 mr-2"
              onClick={() => {
                categoriesTreeModalToggle();
                setSelectedItem(row.data);
              }}
              disabled={props.model.disabled}
            >
              <span style={{ color: "green" }}>
                <i className="fa fa-edit mr-1" />
              </span>
            </button>
            <button
              type="button"
              className="cursor_pointer table-action-btn disabled_cursor p-0 mr-2"
              onClick={() => {
                toggleDeleteModal();
                setSelectedItem(row.data);
              }}
              disabled={props.model.disabled}
            >
              <span style={{ color: "red" }}>
                <i className="fa fa-trash mr-1" />
              </span>
            </button>
          </div>
        ) : (
          ""
        )}
      </>
    );
  };

  useEffect(() => {
    if (tableTreeData.length > 0) {
      const PROCESSED_DATA = tableTreeData.map((node) =>
        ConvertingJsonToRequiredFormat(node)
      );
      setTreeValue(TreeState.create(PROCESSED_DATA.flat()));
      setSelectableTree([...tableTreeData]);
    }
  }, [tableTreeData]);

  return (
    <div className="mr-2">
      <div className="d-flex">
        <ButtonGroup className="mt-2 p-0" dir="ltr">
          <Button
            color="success"
            className="btn-sm"
            onClick={handleOnCollapseAll}
          >
            <i className="align-text-top fas fa-folder " />{" "}
            <span className="names-on-smaller-screens">{t("close_tree")}</span>
          </Button>
          <Button
            color="success"
            className="btn-sm"
            onClick={handleOnExpandAll}
          >
            <i className="align-text-top fas fa-folder-open " />{" "}
            <span className="names-on-smaller-screens">{t("open_tree")}</span>
          </Button>
        </ButtonGroup>
        {spinner(DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA) > -1 ? (
          <div className="d-flex align-items-center">
            <div className="spinner pl-2">
              <LoadingIcon />
            </div>
          </div>
        ) : (
          ""
        )}
      </div>
      <TreeTable
        className="table_tree_view"
        height="235"
        headerHeight="40"
        value={treeValue}
        onChange={handleOnChange}
      >
        <TreeTable.Column
          renderCell={renderSelectionCell}
          renderHeaderCell={renderHeaderCell("actions")}
          grow="0"
          basis="100px"
        />
        <TreeTable.Column
          renderCell={renderIndexCell}
          renderHeaderCell={renderHeaderCell("downtime_message_lists_category")}
          basis="250px"
        />
        <TreeTable.Column
          renderCell={renderMessageCodeCell}
          renderHeaderCell={renderHeaderCell(
            "downtime_message_lists_message_code"
          )}
          basis="200px"
        />
        <TreeTable.Column
          renderCell={renderMessageCell}
          renderHeaderCell={renderHeaderCell("downtime_message_lists_message")}
          basis="250px"
        />
      </TreeTable>
      <AlertModal
        modal={deleteModal}
        toggle={toggleDeleteModal}
        function={deleteMessage}
        message={`Are you sure to delete ${selectedItem.message}.`}
      />
      <DragableModal
        classHandle="handle"
        size="lg"
        toggle={categoriesTreeModalToggle}
        modal={categoriesTreeModal}
        headerTitle={t("downtime_message_lists_change_category")}
      >
        <div className="form-height-without-tabs scrollable">
          <SelectableTree
            selectLeafsOnly={true}
            selectableTree={selectableTree}
            setSelectableTree={setSelectableTree}
            isMultiSelectionEnabled={false}
            openAllSelectedNodeAnssestors={false}
            selectedNodes={selectedNodes}
            setSelectedNodes={setSelectedNodes}
            // rtl={props.rtl.direction}
          />
        </div>
        <hr />
        <Button
          type="button"
          color="success"
          className="submit-button"
          onClick={() => {
            changeCategoryHanlder();
          }}
        >
          {t("submit")}
        </Button>
      </DragableModal>
    </div>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  downtimeMessagesListsId: state.downtimeMessagesLists.downtimeMessagesListsId,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  changeCategory: (data, tableTreeId) =>
    dispatch(downtimeMessagesListsActions.changeCategory(data, tableTreeId)),
  deleteGlobalMessage: (id, tableTreeId) =>
    dispatch(downtimeMessagesListsActions.deleteGlobalMessage(id, tableTreeId)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(TableView);
