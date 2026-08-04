import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import {
  Row,
  Container,
  Col,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
  Button,
} from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { allMessagesConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { allMessagesActions } from "../../Redux/Actions";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import AllCommentsTab from "./AllCommentsTab";

//You can extract any shared component needed from here.
const { Protect } = allSharedComponents;

const { COMPONENT_NAME } = allMessagesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const CommentModal = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [activeTab, setActiveTab] = useState("generalTab");
  const toggle = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const handleSubmit = (event, values) => {
    const dataToSend = {
      incommingMessageId: props.model.id,
      comment: values.comment,
    };

    props.addItem({ ...dataToSend }, props.gridState);
  };

  useEffect(() => {
    if (props.model.id) {
      props.getAllMessageComment(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "generalTab",
                })}
                onClick={() => {
                  toggle("generalTab");
                }}
              >
                {t("general")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "allCommentTab",
                })}
                onClick={() => {
                  toggle("allCommentTab");
                }}
              >
                {t("all_comment")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab">
              <div className="form-height scrollable">
                <AvForm
                  className="form"
                  id="AllMessagesForm"
                  onValidSubmit={handleSubmit}
                >
                  <div className="row m-0">
                    <div className="col">
                      <Protect
                        itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                        itemName="field_comment"
                      >
                        <AvField
                          required
                          type="textarea"
                          name="comment"
                          maxLength="5000"
                          label={t("type_your_comment_below")}
                          disabled={props.model.disabled}
                        />
                      </Protect>
                    </div>
                  </div>
                </AvForm>
              </div>
            </TabPane>
            <TabPane tabId="allCommentTab">
              <div className="form-height scrollable">
                <AllCommentsTab />
              </div>
            </TabPane>
            <hr />
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
                <Button
                  type="submit"
                  form="AllMessagesForm"
                  color="success"
                  className="submit-button"
                  disabled={props.model.disabled}
                >
                  {t("submit")}
                </Button>
              </Protect>
            )}
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(allMessagesActions.addItem(data, gridState)),
  getAllMessageComment: (id) =>
    dispatch(allMessagesActions.getAllMessageComment(id)),
});
// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(CommentModal);
