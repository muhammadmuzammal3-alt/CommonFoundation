import React from "react";
import { connect } from "react-redux";
import { NavLink } from "react-router-dom";
import { useTranslation } from "react-i18next";
import {
  containerActions,
  changeMobileSidebarVisibility,
  updateReportTitle,
} from "../../../redux/actions";

const SidebarLink = (props) => {
  const { t } = useTranslation("common");

  const { title, icon, route, value, reportName } = props;

  const toggleSidebar = () => {
    if (props.show) {
      props.changeMobileSidebarVisibility();
    }
  };
  return (
    <>
      <NavLink
        to={route}
        onClick={() => {
          props.setDropdown(false);
        }}
        activeClassName="sidebar__link-active"
      >
        <li
          className="sidebar__link"
          onClick={() => {
            toggleSidebar();
            if (value && reportName) {
              props.updateReportTitle({ reportName: value, reportTitle: reportName});
            }
          }}
          onContextMenu={(e) => {
            e.preventDefault();

            props.setDropdownPosition({
              xPos: `${e.pageX}px`,
              yPos: `${e.pageY - 100 - window.scrollY}px`,
            });

            if (props.item.screenId) {
              props.setSelectedScreen(props.item.screenId);
            }

            if (props.item.isFavouriteListItem) {
              props.setShowRemoveLink(true);
            } else {
              props.setShowRemoveLink(false);
            }

            props.setDropdown(true);
          }}
        >
          {icon || ""}
          <p className="sidebar__link-title">{t(title)}</p>
        </li>
      </NavLink>
    </>
  );
};
const mapStateToProps = (state) => ({
  show: state.sidebar.show,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  changeMobileSidebarVisibility: () =>
    dispatch(changeMobileSidebarVisibility()),
  setSelectedScreen: (data) =>
    dispatch(containerActions.setSelectedScreen(data)),
  updateReportTitle: (data) => dispatch(updateReportTitle(data)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(SidebarLink);
