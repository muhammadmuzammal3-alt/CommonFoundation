import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import {
  Nav,
  NavItem,
  NavLink,
  TabPane,
  Container,
  TabContent,
} from "reactstrap";
import SourceTab from "./Tabs/SourceTab";
import TriggersTab from "./Tabs/TriggersTab";
import RecipientTab from "./Tabs/RecipientTab";
import ResolutionTab from "./Tabs/ResolutionTab";
import WhenAndWhatTab from "./Tabs/WhenAndWhatTab";
import { alertsSetupActions } from "../../Redux/Actions";

const TABS = {
  TRIGGER: 1,
  SOURCE: 2,
  RECIPIENTS: 3,
  WHEN_AND_WHAT: 4,
  RESOLUTION: 5,
};

const NotificationForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [activeTab, setActiveTab] = useState(TABS.TRIGGER);
  const toggleTab = (tab) => {
    if (activeTab !== tab) {
      setActiveTab(tab);
    }
  };
  const nextStep = () => {
    setActiveTab(activeTab + TABS.TRIGGER);
  };
  const previousStep = () => {
    setActiveTab(activeTab - TABS.TRIGGER);
  };

  useEffect(() => {
    setActiveTab(TABS.TRIGGER);
    //eslint-disable-next-line
  }, [props.formModal]);

  useEffect(() => {
    if (props.model.id) {
      props.setFormState({ ...props.formState, ...props.model });
    }
    setActiveTab(TABS.TRIGGER);
    //eslint-disable-next-line
  }, [props.model, props.tab]);

  return (
    <Container>
      {props.activeTab > 2 ? (
        <div className="tabs tabs_border_right">
          <div className="tabs__wrap">
            <Nav tabs className="mb-2 vertical__tab">
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.TRIGGER,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => toggleTab(TABS.TRIGGER)}
                >
                  {t("alerts_setup_trigger")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.SOURCE,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.SOURCE);
                    props.setFormState({ ...props.formState, ...props.model });
                  }}
                >
                  {t("alerts_setup_source")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.RECIPIENTS,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.RECIPIENTS);
                  }}
                >
                  {t("alerts_setup_recipients")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.WHEN_AND_WHAT,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.WHEN_AND_WHAT);
                  }}
                >
                  {t("alerts_setup_when_and_what")}
                </NavLink>
              </NavItem>
              <NavItem className="cursor_disabled">
                <NavLink
                  className={classnames123({
                    active: activeTab === TABS.RESOLUTION,
                    disabled: !props.model.disabled,
                  })}
                  onClick={() => {
                    toggleTab(TABS.RESOLUTION);
                  }}
                >
                  {t("alerts_setup_resolution")}
                </NavLink>
              </NavItem>
            </Nav>
            <TabContent activeTab={activeTab} className="tabs_content">
              <TabPane tabId={TABS.TRIGGER}>
                <TriggersTab {...props} nextStep={nextStep} />
              </TabPane>
              <TabPane tabId={TABS.SOURCE}>
                <SourceTab
                  {...props}
                  nextStep={nextStep}
                  previousStep={previousStep}
                />
              </TabPane>
              <TabPane tabId={TABS.RECIPIENTS}>
                <RecipientTab
                  {...props}
                  nextStep={nextStep}
                  previousStep={previousStep}
                />
              </TabPane>
              <TabPane tabId={TABS.WHEN_AND_WHAT}>
                <WhenAndWhatTab
                  {...props}
                  nextStep={nextStep}
                  previousStep={previousStep}
                />
              </TabPane>
              <TabPane tabId={TABS.RESOLUTION}>
                <ResolutionTab {...props} previousStep={previousStep} />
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
  formState: state.alertsSetup.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(alertsSetupActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(NotificationForm);
