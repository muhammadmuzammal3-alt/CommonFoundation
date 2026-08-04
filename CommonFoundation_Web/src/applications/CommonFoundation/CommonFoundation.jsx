import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { Route } from "react-router-dom";
import Layout from "../../container/Layout";
import routes from "./CFRoutes";
import { SCREEN_PRIVILIDGES, APPLICATION } from "../../system/global-enums";

const CommonFoundation = (props) => {
  const CategorySequence = {
    machineCategory: [
      "peripherals_types",
      "peripherals",
      "vendors",
      "machine_families",
      "machine_models",
      "machine_configuration",
      "machines",
    ],
    userCategory: ["role", "users", "user_groups", "user_types"],
    organizationCategory: [
      "organizations",
      "locations",
      "organization_types",
      "contacts",
    ],
    commonCategory: [
      "holiday_profiles",
      "working_schedules",
      "audit",
      "translation",
    ],
    spConfiguration: ["service_points", "service_point_groups"],
  };

  const makeMenu = (Category) => {
    const currentRoutes = [];
    Category.forEach((categoryName) => {
      props.privilidges.forEach((Screen) => {
        if (Screen.screenPriviliges !== SCREEN_PRIVILIDGES.NONE) {
          const screenItem = routes.find((f) => f.name === Screen.screenName);
          if (categoryName === Screen.screenName) {
            currentRoutes.push(screenItem);
          }
        }
      });
    });
    return currentRoutes;
  };

  const reportMenu = () => {
    const currentRoutes = [];
    if (props.reports) {
      props.reports.forEach((report) => {
        if (report.applicationId === APPLICATION.COMMON_FOUNDATION) {
          currentRoutes.push({
            name: "devexpressReport",
            reportName: report.reportName,
            title: report.reportMenuName,
            value: report.reportAccessor,
            route: `/devexpressReport/${report.reportMenuName}`,
            icon: <i className="fas fa-file" />,
          });
        }
      });
    }
    return currentRoutes;
  };

  const [MENUITEMS] = useState([
    {
      type: "link",
      name: "dashboard",
      title: "dashboard",
      path: "/dashboard",
      icon: <i className="fas fa-home" />,
    },
    {
      type: "category",
      title: "hardware_configuration",
      icon: <i className="fas fa-cog" />,
      subMenu: makeMenu(CategorySequence.machineCategory),
    },
    {
      type: "category",
      title: "users_roles",
      icon: <i className="fas fa-user" />,
      subMenu: makeMenu(CategorySequence.userCategory),
    },
    {
      type: "category",
      title: "organizations",
      icon: <i className="fas fa-building" />,
      subMenu: makeMenu(CategorySequence.organizationCategory),
    },
    {
      type: "category",
      title: "sp_configuration",
      icon: <i className="fas fa-map-marker-alt" />,
      subMenu: makeMenu(CategorySequence.spConfiguration),
    },
    {
      type: "category",
      title: "reports",
      icon: <i className="fas fa-file" />,
      subMenu: reportMenu(),
    },
    {
      type: "staticLinks",
      subMenu: makeMenu(CategorySequence.commonCategory),
    },
  ]);

  useEffect(() => {
    if (props.reports) {
      for (const i in MENUITEMS) {
        if (MENUITEMS[i].title === "reports") {
          MENUITEMS[i].subMenu = reportMenu();
          break; //  Stop this loop, we found it!
        }
      }
    }
    // eslint-disable-next-line
  }, [props.reports]);

  return (
    <div>
      <Layout MENUITEMS={MENUITEMS} isFavouriteList={true} />
      <div className="container__wrap container_background">
        {routes.map((prop, key) => {
          return (
            <Route key={key} path={prop.route} component={prop.component} />
          );
        })}
      </div>
    </div>
  );
};

//export default CommonFoundation;
const mapStateToProps = (state) => ({
  privilidges: state.authentication.privilidges,
  reports: state.authentication.reports,
});

export default connect(mapStateToProps)(CommonFoundation);
