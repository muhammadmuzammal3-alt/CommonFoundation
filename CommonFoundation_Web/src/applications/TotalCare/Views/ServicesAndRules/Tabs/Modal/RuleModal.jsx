import React, { useState } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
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
import { allSharedComponents } from "../../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../../system";
import { servicesAndRulesActions } from "../../../../Redux/Actions";
import MessagesTab from "./Tabs/MessagesTab";

//You can extract any shared component needed from here.
const { FormInputWrapper, SelectableTree, Protect } = allSharedComponents;

let dummyId = 1;

const RuleModal = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [messageRelation, setMessageRelation] = useState();
  const [selectedNodes, setSelectedNodes] = useState(
    props.formModel.messageCategories
      ? props.formModel.messageCategories.map((i) => ({ id: i.id }))
      : []
  );
  const [selectableTree, setSelectableTree] = useState(props.treeData);

  const [activeTab, setActiveTab] = useState("ruleConfigurationTab");
  const toggleTab = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const handleSubmit = (event, values) => {
    let data = props.formState;
    const object = {
      ...values,
      messageRelation: messageRelation,
      messageCategories: selectedNodes,
      messages: data.globalMessages,
    };

    if (props.formModel.id) {
      let index = data.servicesRules.findIndex(
        (obj) => obj.id === props.formModel.id
      );
      let servicesRules = [...data.servicesRules];
      servicesRules[index] = { ...object, id: props.formModel.id };
      data.servicesRules = [...servicesRules];
      props.setFormState({ ...data });
    } else {
      data.servicesRules = [
        ...data.servicesRules,
        { ...object, id: dummyId++ },
      ];
      props.setFormState({ ...data });
    }
    props.toggle();
  };

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "ruleConfigurationTab",
                })}
                onClick={() => {
                  toggleTab("ruleConfigurationTab");
                }}
              >
                {t("rule_configuration")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "messageCategoriesTab",
                })}
                onClick={() => {
                  toggleTab("messageCategoriesTab");
                }}
              >
                {t("message_categories")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "messagesTab",
                })}
                onClick={() => {
                  toggleTab("messagesTab");
                }}
              >
                {t("messages")}
              </NavLink>
            </NavItem>
          </Nav>

          <TabContent activeTab={activeTab}>
            <TabPane tabId="ruleConfigurationTab">
              <div className="form-height scrollable">
                <AvForm
                  className="form"
                  id="ruleModalForm"
                  onValidSubmit={handleSubmit}
                >
                  <div className="row m-0">
                    <FormInputWrapper
                      isRequired
                      label="rule_short_description"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_rule_description"
                    >
                      <AvField
                        required
                        type="text"
                        name="ruleName"
                        maxLength="50"
                        className="input-height"
                        value={props.formModel.ruleName}
                        disabled={props.formModel.disabled}
                      />
                    </FormInputWrapper>
                    <div className=" col-md-6 col-sm-6 col-12"></div>
                    <FormInputWrapper
                      isRequired
                      label="rule_detailed_description"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_rule_description"
                    >
                      <AvField
                        required
                        type="textarea"
                        name="description"
                        maxLength="500"
                        value={props.formModel.description}
                        disabled={props.formModel.disabled}
                      />
                    </FormInputWrapper>
                  </div>
                </AvForm>
              </div>
            </TabPane>
            <TabPane tabId="messageCategoriesTab">
              <div className="form-height scrollable">
                <SelectableTree
                  selectableTree={selectableTree}
                  setSelectableTree={setSelectableTree}
                  isMultiSelectionEnabled={true}
                  selectLeafsOnly={false}
                  openAllSelectedNodeAnssestors={true}
                  selectedNodes={selectedNodes}
                  setSelectedNodes={setSelectedNodes}
                />
              </div>
            </TabPane>
            <TabPane tabId="messagesTab">
              <div className="form-height scrollable">
                <MessagesTab
                  messageRelation={messageRelation}
                  setMessageRelation={setMessageRelation}
                  {...props}
                />
              </div>
            </TabPane>
            <hr />
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="btn_submit"
            >
              <Button
                type="submit"
                form="ruleModalForm"
                className="submit-button"
                color="success"
                disabled={props.formModel.disabled}
              >
                {props.formModel.id ? t("update") : t("submit")}{" "}
              </Button>
            </Protect>
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  treeData: state.globalMessagesCategories.treeData,
  formState: state.servicesAndRules.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(servicesAndRulesActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(RuleModal);
