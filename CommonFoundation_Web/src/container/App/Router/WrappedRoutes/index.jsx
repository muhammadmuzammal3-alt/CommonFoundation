import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import { withRouter, useLocation, useHistory } from "react-router-dom";
import { TabContent, TabPane, Nav, NavItem, NavLink } from "reactstrap";
import { Applications } from "./applications";
import Topbar from "../../../Layout/topbar/Topbar";
import { NavigateToDefault } from "../../../../system/history";
import {
  changeMobileSidebarVisibility,
  changeSidebarVisibility,
} from "../../../../redux/actions/sidebarActions";

let defaultApplicationRoutes = {};

//Used to generate tab pans and application title dropdown dynamically
const ApplicationContainer = (props) => {
  const { t } = useTranslation("common");

  const location = useLocation();
  const history = useHistory();

  // Initialize default routes for each application

  // eslint-disable-next-line
  Applications.map((application) => {
    defaultApplicationRoutes = {
      [application.tabId]: application.defaultRoute,
      ...defaultApplicationRoutes,
    };
  });
  const [lastVisitedRoutes, setLastVisitedRoutes] = useState({
    ...defaultApplicationRoutes,
  });

  // check and update last visited route on every route change
  useEffect(() => {
    // eslint-disable-next-line
    Applications.map((application) => {
      if (location.pathname.indexOf(application.routeExtention) !== -1) {
        setLastVisitedRoutes({
          ...lastVisitedRoutes,
          [application.tabId]: { ...location },
        });
        setActiveTab(application.tabId);
      }
    });
    // eslint-disable-next-line
  }, [location]);

  // On refresh window navigate to dashboard of commonn foundation
  useEffect(() => {
    window.addEventListener("beforeunload", navigateToDashboard);
    return () => {
      window.removeEventListener("beforeunload", navigateToDashboard);
    };
    // eslint-disable-next-line
  }, []);

  const navigateToDashboard = (e) => {
    e.preventDefault();
    const currentApplicationTitle = props.applicationList[0];
    NavigateToDefault(history, Applications, currentApplicationTitle);
  };

  const [DefaultApplication, setDefaultApplication] = useState({
    title: "common_foundation",
    tabId: "commonFoundationTab",
  });

  //Initialize and toggle tabs.
  const [activeTab, setActiveTab] = useState(DefaultApplication.tabId);
  const toggle = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  //Application dropdown title in navbar.
  const [applicationDropdownTitle, setApplicationDropdownTitle] = useState(
    DefaultApplication.title
  );

  //Navlinks list for dynamically generate tabs.
  const [activeTabsList, setActiveTabsList] = useState([
    DefaultApplication.tabId,
  ]);

  useEffect(() => {
    if (props.applicationList && props.applicationList.length > 0) {
      // eslint-disable-next-line
      Applications.map((application) => {
        if (props.applicationList[0] === application.title) {
          setDefaultApplication({
            title: application.title,
            tabId: application.tabId,
          });
          setActiveTab(application.tabId);
          setApplicationDropdownTitle(application.title);
          setActiveTabsList([application.tabId]);
        }
      });
    }
    // eslint-disable-next-line
  }, [props.applicationList]);

  const sidebarVisibility = () => {
    props.dispatch(changeSidebarVisibility());
  };

  const mobileSidebarVisibility = () => {
    props.dispatch(changeMobileSidebarVisibility());
  };

  const addApplicationToContainer = (tabId) => {
    // check if application tab is already added then navigate to that tab otherwise
    // add new tab for that application and navigate to it.

    let newTabsList = [...activeTabsList];
    if (![...activeTabsList].includes(tabId)) {
      newTabsList = [...activeTabsList, tabId];
    }
    setActiveTabsList(newTabsList);
    setActiveTab(tabId);
    history.replace(lastVisitedRoutes[tabId].pathname, {
      name: lastVisitedRoutes[tabId].state.name,
    });
  };

  return (
    <div>
      <Topbar
        changeMobileSidebarVisibility={mobileSidebarVisibility}
        changeSidebarVisibility={sidebarVisibility}
        addApplicationToContainer={addApplicationToContainer}
        applicationDropdownTitle={applicationDropdownTitle}
        setApplicationDropdownTitle={setApplicationDropdownTitle}
        Applications={Applications}
        DefaultApplication={DefaultApplication}
      />
      <div className="tabs tabs--bordered-bottom">
        <Nav tabs className="container-tabs-top hide-tabs-for-small-screen">
          {/* eslint-disable-next-line*/}
          {activeTabsList.map((tab, index) => {
            return (
              <NavItem className="cursor_pointer" key={index}>
                <NavLink
                  className={classnames123({
                    active: activeTab === tab,
                  })}
                  onClick={() => {
                    toggle(tab);
                    setApplicationDropdownTitle(tab);
                    history.replace(lastVisitedRoutes[tab].pathname, {
                      name: lastVisitedRoutes[tab].state.name,
                    });
                  }}
                >
                  {t(tab)}
                </NavLink>
              </NavItem>
            );
          })}
        </Nav>
        <TabContent activeTab={activeTab}>
          {Applications.map((application, index) => {
            return (
              <TabPane tabId={application.tabId} key={index}>
                {application.applicationComponent}
              </TabPane>
            );
          })}
        </TabContent>
      </div>
    </div>
  );
};

export default withRouter(
  connect((state) => ({
    applicationList: state.authentication.applicationsList,
  }))(ApplicationContainer)
);
