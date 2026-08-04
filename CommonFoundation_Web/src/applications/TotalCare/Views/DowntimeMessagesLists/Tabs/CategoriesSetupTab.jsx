import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Container, Row, Col, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import TreeView from "./TreeStructure/TreeView";
import {
  globalSystemConstants,
  downtimeMessagesListsConstants,
} from "../../../Constants";
import { downtimeMessagesListsActions } from "../../../Redux/Actions";

const { COMPONENT_NAME } = downtimeMessagesListsConstants;

const CategoriesSetupTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [tree, setTree] = useState([...props.treeData]);

  //Set the updated tree from server into our local component state.
  useEffect(() => {
    setTree([...props.treeData]);
    //eslint-disable-next-line
  }, [props.treeData]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs_scrollable">
            <TreeView
              tree={tree}
              setTree={setTree}
              rtl={props.rtl}
              downtimeMessageCategoryId={props.downtimeMessagesListsId}
              {...props}
            />
          </div>
          <hr />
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
            {spinner(globalSystemConstants.WIZARD_STEP_CHANGE) > -1 ? (
              <div className="text-center mr-3">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="submit"
                color="success"
                className="icon icon--right btn btn-next btn-success btn-sm pull-right"
                onClick={() =>
                  props.getTableTreeData(props.downtimeMessagesListsId)
                }
                disabled={props.model.disabled}
              >
                <p>
                  {t("next")} <ChevronRightIcon />
                </p>
              </Button>
            )}
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  treeData: state.downtimeMessagesLists.treeData,
  downtimeMessagesListsId: state.downtimeMessagesLists.downtimeMessagesListsId,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getTableTreeData: (id) =>
    dispatch(downtimeMessagesListsActions.getTableTreeData(id)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(CategoriesSetupTab);
