import React from "react";
import classNames from "classnames";
import { connect } from "react-redux";
import { withRouter } from "react-router-dom";
import Sidebar from "./sidebar/Sidebar";
import {
  changeThemeToDark,
  changeThemeToLight,
  changeMobileSidebarVisibility,
} from "../../redux/actions";

const Layout = (props) => {
  const { dispatch, customizer, sidebar} = props;

  const changeToDark = () => {
    dispatch(changeThemeToDark());
  };

  const changeToLight = () => {
    dispatch(changeThemeToLight());
  };

  const layoutClass = classNames({
    layout: true,
    "layout--collapse": sidebar.collapse,
    "layout--top-navigation": customizer.topNavigation,
  });

  return (
    <div className={layoutClass}>
      <Sidebar
        MENUITEMS={props.MENUITEMS}
        isFavouriteList={props.isFavouriteList}
        sidebar={sidebar}
        changeToDark={changeToDark}
        changeToLight={changeToLight}
        changeMobileSidebarVisibility={changeMobileSidebarVisibility}
      />
    </div>
  );
};

export default withRouter(
  connect((state) => ({
    customizer: state.customizer,
    sidebar: state.sidebar,
  }))(Layout)
);
