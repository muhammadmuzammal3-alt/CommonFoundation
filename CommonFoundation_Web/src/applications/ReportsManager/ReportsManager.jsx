import React from "react";
import { Route } from "react-router-dom";
import { connect } from "react-redux";
import Layout from "../../container/Layout";
import routes from "./RMRoutes";
import { SCREEN_PRIVILIDGES } from "../../system/global-enums";

const ReportsManager = (props) => {
    const CategorySequence = {
        commonCategory: ["adminReports"],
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

    const MENUITEMS = [
        {
            type: "staticLinks",
            subMenu: makeMenu(CategorySequence.commonCategory),
        },
    ];
    return (
        <div>
            <Layout MENUITEMS={MENUITEMS} />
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

const mapStateToProps = (state) => ({
    privilidges: state.authentication.privilidges,
});
export default connect(mapStateToProps, null)(ReportsManager);
