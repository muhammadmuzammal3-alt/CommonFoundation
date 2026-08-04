import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import {
  Container,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
} from "reactstrap";
import {
  downtimeMessagesListsActions,
  systemActions,
} from "../../Redux/Actions";
import ListSetupTab from "./Tabs/ListSetupTab";
import MessageSetupTab from "./Tabs/MessageSetupTab";
import CategoriesSetupTab from "./Tabs/CategoriesSetupTab";

const TABS = {
  ListSetup: 1,
  CategoriesSetup: 2,
  MessagesSetup: 3,
};

const DowntimeMessagesListsForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState(TABS.ListSetup);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
    }
  };
  const nextTab = () => {
    setActiveTab(activeTab + TABS.ListSetup);
  };
  const previousTab = () => {
    setActiveTab(activeTab - TABS.ListSetup);
  };

  useEffect(() => {
    if (props.model.id || props.tab) {
      props.setFormState({ ...props.formState, ...props.model });
    }
    setActiveTab(TABS.ListSetup);
    //eslint-disable-next-line
  }, [props.model, props.tab]);

  useEffect(() => {
    if (
      props.isWizardStepChangeCompleteValue &&
      activeTab !== TABS.MessagesSetup
    ) {
      nextTab();
    }
    props.isWizardStepChangeComplete(false);
    //eslint-disable-next-line
  }, [props.isWizardStepChangeCompleteValue]);

  return (
    <Container>
      {props.tab ? (
        <div className="tabs tabs_border_right">
          <div className="tabs__wrap">
            <Nav tabs className="mb-2 vertical__tab">
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.ListSetup,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.ListSetup)}
                >
                  {t("downtime_messages_lists_list_setup")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.CategoriesSetup,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.CategoriesSetup);
                    props.getTreeData(props.model.id);
                  }}
                >
                  {t("downtime_messages_lists_categories_setup")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.MessagesSetup,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => props.getTableTreeData(props.model.id)}
                >
                  {t("downtime_messages_lists_messages_setup")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.ListSetup}>
                <ListSetupTab {...props} />
              </TabPane>
              <TabPane tabId={TABS.CategoriesSetup}>
                <CategoriesSetupTab
                  nextTab={nextTab}
                  previousTab={previousTab}
                  {...props}
                />
              </TabPane>
              <TabPane tabId={TABS.MessagesSetup}>
                <MessageSetupTab previousTab={previousTab} {...props} />
              </TabPane>
            </TabContent>
          </div>
        </div>
      ) : (
        ""
      )}
    </Container>
  );
};

const mapStateToProps = (state) => ({
  formState: state.downtimeMessagesLists.formState,
  isWizardStepChangeCompleteValue: state.system.isWizardStepChangeComplete,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) =>
    dispatch(downtimeMessagesListsActions.setFormState(data)),
  getTreeData: (id) => dispatch(downtimeMessagesListsActions.getTreeData(id)),
  getTableTreeData: (data) =>
    dispatch(downtimeMessagesListsActions.getTableTreeData(data)),
  isWizardStepChangeComplete: (flag) =>
    dispatch(systemActions.isWizardStepChangeComplete(flag)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(DowntimeMessagesListsForm);
