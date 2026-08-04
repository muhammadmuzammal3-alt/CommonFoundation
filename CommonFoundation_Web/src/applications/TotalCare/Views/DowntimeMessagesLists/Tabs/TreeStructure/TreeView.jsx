import React, { useState, useEffect } from "react";
import { Button, ButtonGroup } from "reactstrap";
import { connect } from "react-redux";
import styled from "styled-components";
import { toast } from "react-toastify";
import Tooltip from "react-power-tooltip";
import { EditText } from "react-edit-text";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { allSharedComponents, customToast } from "../../../../../../shared";
import { downtimeMessagesListsActions } from "../../../../Redux/Actions";
import { downtimeMessagesListsConstants } from "../../../../Constants";

//You can extract any shared component needed from here.
const { DragableModal, AlertModal, SelectableTree } = allSharedComponents;
const { COMPONENT_NAME, DOWNTIME_MESSAGES_LIST_TREE_DATA } =
  downtimeMessagesListsConstants;

const TreeLine = styled.button`
  font-family: Menlo, Consolas, monospace;
  background: none;
  color: inherit;
  border: none;
  display: flex;
  padding: 0;
  font: inherit;
  cursor: pointer;
  outline: inherit;
  cursor: not-allowed;
`;

function AddItem({ parent, funcs, disabled }) {
  return (
    <li className="list-unstyled ml-3">
      <TreeLine
        onClick={() => {
          funcs.modeltoggle(true);
          funcs.setSelectedParent(parent);
        }}
        disabled={disabled}
      >
        <span className=" add-icon-size mx-2">
          <i className="fa fa-plus-circle" aria-hidden="true" />
        </span>
      </TreeLine>
    </li>
  );
}

function TreeItem({ item, funcs, rtl }) {
  const {
    tree,
    toggleOpen,
    setSelectedParent,
    modeltoggle,
    editNode,
    moveModeltoggle,
    moveTreeNodeUp,
    moveTreeNodeDown,
    downtimeMessageCategoryId,
    disabled,
  } = funcs;
  const { t } = useTranslation("common");

  const [description, setDescription] = useState(item.description);

  useEffect(() => {
    setDescription(item.description);
    //eslint-disable-next-line
  }, [item]);

  const handleSave = ({ name, value, previousValue }) => {
    if (value !== "") {
      editNode(item.id, {
        tree: tree,
        id: item.id,
        parentId: item.parentId,
        description: value,
        sequenceId: item.sequenceId,
        downtimeMessageCategoryId: downtimeMessageCategoryId,
      });
    } else {
      setDescription(previousValue);
    }
  };

  const [isMenuShow, setIsMenuShow] = useState(false);
  const showMenu = (bool) => {
    setIsMenuShow(bool);
  };

  const [deleteModal, setDeleteModal] = useState(false);
  const toggleDeleteModal = () => {
    setDeleteModal((prevState) => !prevState);
  };

  const deleteNode = () => {
    funcs.deleteNode(item.id, {
      tree: tree,
      downtimeMessageCategoryId: downtimeMessageCategoryId,
    });
    toggleDeleteModal();
  };

  const onInputChange = (value) => {
    const re = /^[A-Za-z0-9\s]+$/;
    if (value === "" || (re.test(value) && value.length <= 50))
      setDescription(value);
  };

  return (
    <>
      <li className="differ-border">
        <TreeLine>
          {item.inverseParent && item.inverseParent.length > 0 ? (
            <span className="mr-2">
              {item.isOpen ? (
                <span
                  className="d-flex middle-icon"
                  onClick={() => toggleOpen(item)}
                >
                  {rtl === "rtl" ? (
                    <>
                      <i className="align-text-top fas fa-folder-open "></i>
                      <i className="align-text-top fas fa-caret-down mr-1"></i>
                    </>
                  ) : (
                    <>
                      <i className="align-text-top fas fa-caret-down mr-1"></i>
                      <i className="align-text-top fas fa-folder-open "></i>
                    </>
                  )}
                </span>
              ) : (
                <span
                  className="d-flex middle-icon"
                  onClick={() => toggleOpen(item)}
                >
                  {rtl === "rtl" ? (
                    <>
                      <i className="align-text-top fas fa-folder "></i>
                      <i className="align-text-top fas fa-caret-left mr-1"></i>
                    </>
                  ) : (
                    <>
                      <i className="align-text-top fas fa-caret-right mr-1"></i>
                      <i className="align-text-top fas fa-folder "></i>
                    </>
                  )}
                </span>
              )}
            </span>
          ) : (
            <span className="mr-2">
              <i className="align-middle list-icon-size fas fa-circle"></i>
            </span>
          )}

          <div
            style={{ position: "relative" }}
            onMouseOver={() => showMenu(disabled ? false : true)}
            onMouseLeave={() => showMenu(false)}
          >
            <EditText
              name="description"
              style={{
                color: "#646777",
                marginRight: rtl === "ltr" && "15px",
                marginLeft: rtl === "rtl" && "15px",
              }}
              value={t(description)}
              onChange={onInputChange}
              onSave={handleSave}
              readonly={disabled}
            />
            <Tooltip
              show={isMenuShow}
              arrowAlign="start"
              fontSize="13px"
              padding="7px 10px"
              hoverBackground="#ffffff"
              hoverColor="#646777"
              textBoxWidth="270px"
              position={rtl === "rtl" ? "left start" : "right start"}
            >
              <span className="action-menu">
                <span
                  className="action-menu-item text-success"
                  onClick={(e) => {
                    e.stopPropagation();
                    moveModeltoggle(true);
                    setSelectedParent(item);
                  }}
                >
                  {t("change_parent")}
                </span>
                <span>{" | "}</span>
                <span
                  className="action-menu-item text-info"
                  onClick={(e) => {
                    e.stopPropagation();
                    moveTreeNodeUp(item.id, {
                      tree: tree,
                      downtimeMessageCategoryId: downtimeMessageCategoryId,
                    });
                  }}
                >
                  {t("up")}
                </span>
                <span>{" | "}</span>
                <span
                  className="action-menu-item text-info"
                  onClick={(e) => {
                    e.stopPropagation();
                    moveTreeNodeDown(item.id, {
                      tree: tree,
                      downtimeMessageCategoryId: downtimeMessageCategoryId,
                    });
                  }}
                >
                  {t("down")}
                </span>
                <span>{" | "}</span>
                <span
                  className="action-menu-item text-success"
                  onClick={(e) => {
                    e.stopPropagation();
                    modeltoggle(true);
                    setSelectedParent(item);
                  }}
                >
                  {t("add")}
                </span>
                <span>{" | "}</span>
                <span
                  className="action-menu-item text-danger"
                  onClick={(e) => {
                    e.stopPropagation();
                    toggleDeleteModal();
                  }}
                >
                  {t("delete")}
                </span>
              </span>
            </Tooltip>
          </div>
        </TreeLine>
        {item.inverseParent && item.isOpen && (
          <TreeList
            item={item}
            tree={item.inverseParent}
            funcs={funcs}
            rtl={rtl}
          />
        )}
      </li>
      <AlertModal
        modal={deleteModal}
        toggle={toggleDeleteModal}
        function={deleteNode}
        message={`Are you sure to delete ${t(item.description)}.`}
      />
    </>
  );
}

function TreeList({ item, tree, funcs, rtl }) {
  return (
    //Generate tree
    <ul className="list-unstyled pl-4">
      {tree.map((child, index) => (
        <TreeItem key={index} item={child} funcs={funcs} rtl={rtl} />
      ))}
    </ul>
  );
}

const TreeView = (props) => {
  const { disabled } = props.model;
  const {
    tree,
    setTree,
    deleteNode,
    editNode,
    moveNode,
    moveTreeNodeUp,
    moveTreeNodeDown,
    rtl,
    downtimeMessageCategoryId,
  } = props;
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedParent, setSelectedParent] = useState({});
  const [selectedNodes, setSelectedNodes] = useState([]);
  const [selectableTree, setSelectableTree] = useState([...tree]);

  const [modal, setModal] = useState(false);
  const modeltoggle = (flag) => {
    if (!flag) {
      //Reset Modal State
      setSelectedParent({});
    }
    setModal(!modal); //Used to toggle Modal.
  };

  const [moveModal, setMoveModal] = useState(false);
  const moveModeltoggle = (flag) => {
    if (!flag) {
      setSelectedNodes([]);
    }
    setMoveModal(!moveModal); //Used to toggle Modal.
  };

  const toggleOpen = (item) => {
    //open or close selected node sub tree
    const newTree = [...tree];
    item.isOpen = !item.isOpen;
    setTree(newTree);
  };

  const handleSubmit = (event, values) => {
    //Add Case
    if (!selectedParent) {
      //Add with no parent i.e Root Node
      props.addNode({
        tree: tree,
        parentId: null,
        description: values.description,
        downtimeMessageCategoryId: downtimeMessageCategoryId,
      });
    } else {
      //Add in Selected parent
      props.addNode({
        tree: tree,
        parentId: selectedParent.id,
        description: values.description,
        downtimeMessageCategoryId: downtimeMessageCategoryId,
      });
    }
    modeltoggle(false); //Close the Add Modal
  };

  const openOrCloseWholeTree = (tree, flag) => {
    tree.forEach((x) => {
      x.isSelected = false;
      x.isOpen = flag;

      if (x.inverseParent != null && x.inverseParent.length > 0) {
        openOrCloseWholeTree(x.inverseParent, flag);
      }
    });
  };

  const moveNodeHandler = () => {
    if (selectedNodes && selectedNodes.length > 0) {
      moveNode(selectedParent.id, {
        tree: tree,
        id: selectedParent.id,
        parentId: selectedNodes[0].id,
        description: selectedParent.description,
        downtimeMessageCategoryId: downtimeMessageCategoryId,
      });
      moveModeltoggle(false);
    } else {
      customToast("Please select a node.", toast.TYPE.ERROR);
    }
  };
  useEffect(() => {
    openOrCloseWholeTree(tree, false);
    //eslint-disable-next-line
  }, []);

  useEffect(() => {
    setSelectableTree([...tree]);
    //eslint-disable-next-line
  }, [tree]);

  const funcs = {
    tree,
    setTree,
    deleteNode,
    editNode,
    moveTreeNodeUp,
    moveTreeNodeDown,
    toggleOpen,
    modeltoggle,
    moveModeltoggle,
    setSelectedParent,
    openOrCloseWholeTree,
    downtimeMessageCategoryId,
    disabled,
  };

  return (
    <>
      <div className="d-flex">
        <ButtonGroup className="mt-4" dir="ltr">
          <Button
            color="success"
            className="px-4"
            onClick={() => {
              openOrCloseWholeTree(tree, false);
              props.updateTreeInRedux(tree);
            }}
          >
            <i className="align-text-top fas fa-folder " />{" "}
            <span className="names-on-smaller-screens">{t("close_tree")}</span>
          </Button>
          <Button
            color="success"
            className="px-4"
            onClick={() => {
              openOrCloseWholeTree(tree, true);
              props.updateTreeInRedux(tree);
            }}
          >
            <i className="align-text-top fas fa-folder-open " />{" "}
            <span className="names-on-smaller-screens">{t("open_tree")}</span>
          </Button>
        </ButtonGroup>
        {spinner(DOWNTIME_MESSAGES_LIST_TREE_DATA) > -1 ? (
          <div className="d-flex align-items-center">
            <div className="spinner pl-2">
              <LoadingIcon />
            </div>
          </div>
        ) : (
          ""
        )}
      </div>
      <div className="menu-list">
        <TreeList tree={tree} funcs={funcs} rtl={rtl} />
      </div>

      <DragableModal
        size="sm"
        modal={modal}
        classHandle="handle"
        toggle={modeltoggle}
        firstComponentName={""}
        firstSpinnerConstant={""}
        headerTitle={t("add_new")}
      >
        <AvForm
          id="NodeDescription"
          className="form"
          onValidSubmit={handleSubmit}
        >
          <div className="row m-0">
            <div className="col-12 p-0">
              <span className="form__form-group-label">{t("description")}</span>
              <span className="required-class"> *</span>
              <AvField
                required
                type="text"
                maxLength="50"
                name="description"
                className="input-height"
                value={""}
                errorMessage={t("configurational_data_field")}
                validate={{
                  required: { value: true },
                  pattern: {
                    value: /^[A-Za-z0-9\s]+$/,
                  },
                }}
              />
            </div>
            <hr />
            <div className=" col-12 p-0">
              <Button
                type="submit"
                color="success"
                form="NodeDescription"
                className="submit-button"
              >
                {t("submit")}
              </Button>
            </div>
          </div>
        </AvForm>
      </DragableModal>
      <DragableModal
        size="lg"
        modal={moveModal}
        classHandle="handle"
        toggle={moveModeltoggle}
        firstComponentName={""}
        firstSpinnerConstant={""}
        headerTitle={t("change_parent")}
      >
        <div className="form-height-without-tabs scrollable">
          <div className="menu-list pl-4">
            <h4>
              <span className="font-weight-bold">
                {t("selected_node_path")}
              </span>
              {"  "}
              {selectedParent.path !== undefined
                ? selectedParent.path
                    .split(" > ")
                    .map((item) => t(item))
                    .join(" > ")
                : ""}
            </h4>
          </div>
          <SelectableTree
            selectLeafsOnly={false}
            selectedNodes={selectedNodes}
            isMultiSelectionEnabled={false}
            setSelectedNodes={setSelectedNodes}
            selectableTree={[...selectableTree]}
            openAllSelectedNodeAnssestors={false}
            setSelectableTree={setSelectableTree}
            rtl={rtl}
          />
        </div>
        <hr />
        <Button
          type="button"
          color="success"
          className="submit-button"
          onClick={() => {
            moveNodeHandler();
          }}
        >
          {t("submit")}
        </Button>
      </DragableModal>
      <AddItem parent={{}} funcs={funcs} disabled={props.model.disabled} />
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addNode: (node) => dispatch(downtimeMessagesListsActions.addNode(node)),
  editNode: (id, node) =>
    dispatch(downtimeMessagesListsActions.editNode(id, node)),
  moveNode: (id, node) =>
    dispatch(downtimeMessagesListsActions.moveNode(id, node)),
  deleteNode: (id, data) =>
    dispatch(downtimeMessagesListsActions.deleteNode(id, data)),
  moveTreeNodeUp: (id, data) =>
    dispatch(downtimeMessagesListsActions.moveTreeNodeUp(id, data)),
  moveTreeNodeDown: (id, data) =>
    dispatch(downtimeMessagesListsActions.moveTreeNodeDown(id, data)),
  updateTreeInRedux: (data) =>
    dispatch(downtimeMessagesListsActions.updateTreeInRedux(data)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(TreeView);
