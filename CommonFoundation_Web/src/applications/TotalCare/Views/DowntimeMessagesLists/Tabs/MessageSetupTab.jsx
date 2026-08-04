import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Button, Container, Row, Col } from "reactstrap";
import { GENERIC_CRUD } from "../../../../../system";
import { downtimeMessagesListsConstants } from "../../../Constants";
import { allSharedComponents } from "../../../../../shared";
import {
  downtimeMessagesListsActions,
  systemActions,
} from "../../../Redux/Actions";
import TableView from "./TreeStructure/TableView";
import GlobalMessagesModal from "../Modals/GlobalMessagesModal";

const { COMPONENT_NAME } = downtimeMessagesListsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

//You can extract any shared component needed from here.
const { DragableModal } = allSharedComponents;

const MessageSetupTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [tableTree, setTableTree] = useState([...props.tableTreeData]);
  const [selectedNodeId, setSelectedNodeId] = useState(null);

  const [addMessageModal, setAddMessageModal] = useState(false);
  const addMessageModalToggle = (flag) => {
    setAddMessageModal(!addMessageModal); //Used to toggle Import Date Modal.
  };

  const selectedRow = (id) => {
    setSelectedNodeId(id);
    addMessageModalToggle(true);
  };

  //Set the updated tree from server into our local component state.
  useEffect(() => {
    setTableTree([...props.tableTreeData]);
    //eslint-disable-next-line
  }, [props.tableTreeData]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs_scrollable">
            <TableView
              tableTreeData={tableTree}
              selectedRow={selectedRow}
              {...props}
            />
          </div>
          <hr className="mt-2"/>
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center mr-3">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="button"
                color="success"
                className="btn btn-submit btn-success btn-sm pull-right"
                onClick={() => props.isModalFormVisible(false)}
                disabled={props.model.disabled}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )}
          </div>
        </Col>
      </Row>
      <DragableModal
        classHandle="handle"
        size="lg"
        toggle={addMessageModalToggle}
        modal={addMessageModal}
        headerTitle={t("global_messages")}
      >
        <GlobalMessagesModal
          selectedNodeId={selectedNodeId}
          gridAllData={props.allGlobalMessages}
          dataToSend={props.addGlobalMessage}
          toggle={addMessageModalToggle}
          downtimeMessagesListsId={props.downtimeMessagesListsId}
        />
      </DragableModal>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  tableTreeData: state.downtimeMessagesLists.tableTreeData,
  allGlobalMessages: state.downtimeMessagesLists.allGlobalMessages,
  downtimeMessagesListsId: state.downtimeMessagesLists.downtimeMessagesListsId,
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addGlobalMessage: (data, tableTreeId) =>
    dispatch(downtimeMessagesListsActions.addGlobalMessage(data, tableTreeId)),
  isModalFormVisible: (data) =>
    dispatch(systemActions.isModalFormVisible(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(MessageSetupTab);
