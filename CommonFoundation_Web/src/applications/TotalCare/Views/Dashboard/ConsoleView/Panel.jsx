import React, { useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import {
  Card,
  CardBody,
  Collapse,
  Dropdown,
  DropdownToggle,
  DropdownMenu,
  DropdownItem,
} from "reactstrap";
import DownIcon from "mdi-react/ChevronDownIcon";
import AutorenewIcon from "mdi-react/AutorenewIcon";
import MinusIcon from "mdi-react/MinusIcon";
import LoadingIcon from "mdi-react/LoadingIcon";
import { VIEW_TYPE, GENERIC_CRUD } from "../../../../../system";
import { dashboardActions } from "../../../Redux/Actions";
import { dashboardConstants } from "../../../Constants";
import ReactTimeAgo from "react-time-ago";
import TimeAgo from "javascript-time-ago";
import en from "javascript-time-ago/locale/en.json";
import ru from "javascript-time-ago/locale/ru.json";

TimeAgo.addDefaultLocale(en);
TimeAgo.addLocale(ru);

const { COMPONENT_NAME, REFRESH_CONSOLE_DATA } = dashboardConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

const Panel = (props) => {
  const {
    before,
    children,
    setCurrentViewType,
    getRefreshConsoleData,
    spinnerActions,
    console,
    minWidth,
    handle,
  } = props;

  const customStyle = {
    backgroundColor: console.colourB === "" ? "" : `#${console.colourB}`,
  };

  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) => spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [spinnerActions]
  );

  const [collapse, setCollapse] = useState(true);

  const [dropdownOpen, setDropdownOpen] = useState(false);
  const toggleDropdown = () => {
    setDropdownOpen((prevState) => !prevState);
  };

  const toggleCollapse = () => {
    setCollapse((prevState) => !prevState);
  };

  // your async logic here
  const onRefresh = () => {
    props.setDate(new Date());
    getRefreshConsoleData(console.consoleId);
  };

  const updateViewType = (consoleId, viewTypeId) => {
    setCurrentViewType(viewTypeId);
    props.updateConsoleViewTypePreference(consoleId, viewTypeId);
  };

  return (
    <>
      <Card
        className={`panel panel_height ${console.colourB === "" ? "no_color" : "panel__header"
          }
          ${minWidth ? minWidth : ""}`}
      >
        <CardBody className="panel__body panel_body">
          {spinner(RETRIEVE_All + REFRESH_CONSOLE_DATA + console.consoleId) >
            -1 ? (
            <div className="panel__refresh">
              <LoadingIcon />
            </div>
          ) : (
            <>
              <div className="panel__btns panel_button">
                <div className="refresh_time">
                  <ReactTimeAgo date={props.date} timeStyle="round-minute" />
                </div>
                <button
                  className="panel__btn panel__buttons"
                  type="button"
                  onClick={onRefresh}
                >
                  <AutorenewIcon />
                </button>
                <button
                  className="panel__btn panel__buttons"
                  type="button"
                  onClick={toggleCollapse}
                >
                  <MinusIcon />
                </button>
                <div>
                  <Dropdown
                    size="sm"
                    isOpen={dropdownOpen}
                    toggle={toggleDropdown}
                    className="topbar__collapse topbar__collapse--language dropdown-button-width"
                  >
                    <DropdownToggle
                      nav
                      dir="rtl"
                      className="panel_header_btn topbar__btn nav-dropdown-title dropdown-icon-position"
                    >
                      <DownIcon className="topbar__icon viewtype_dropdown_btn" />
                    </DropdownToggle>
                    <DropdownMenu className="nav-dropdown panel_dropdown" right>
                      <DropdownItem
                        className="topbar__language-btn  nav-dropdown-button cursor_pointer"
                        onClick={() => {
                          updateViewType(
                            console.consoleId,
                            VIEW_TYPE.CONDENSED
                          );
                        }}
                      >
                        <span className="topbar__language-btn-title py-1 nav-dropdown-button">
                          {t("condensed")}
                        </span>
                      </DropdownItem>
                      <DropdownItem
                        className="topbar__language-btn  nav-dropdown-button cursor_pointer"
                        onClick={() => {
                          updateViewType(console.consoleId, VIEW_TYPE.ICON);
                        }}
                      >
                        <span className="topbar__language-btn-title py-1 nav-dropdown-button">
                          {t("icon")}
                        </span>
                      </DropdownItem>
                      <DropdownItem
                        className="topbar__language-btn  nav-dropdown-button cursor_pointer"
                        onClick={() => {
                          updateViewType(console.consoleId, VIEW_TYPE.DETAILED);
                        }}
                      >
                        <span className="topbar__language-btn-title py-1 nav-dropdown-button">
                          {t("detailed")}
                        </span>
                      </DropdownItem>
                      <DropdownItem
                        className="topbar__language-btn  nav-dropdown-button cursor_pointer"
                        onClick={() => {
                          updateViewType(console.consoleId, VIEW_TYPE.GOOGLE);
                        }}
                      >
                        <span className="topbar__language-btn-title py-1 nav-dropdown-button">
                          {t("google")}
                        </span>
                      </DropdownItem>
                    </DropdownMenu>
                  </Dropdown>
                </div>
              </div>
            </>
          )}
          <div className="panel__title" style={customStyle} {...handle}>
            <h5 className="bold-text">{console.consoleName}</h5>
          </div>
          <Collapse isOpen={collapse}>
            <div className="panel__content">{children}</div>
          </Collapse>
        </CardBody>
      </Card>
      {before}
    </>
  );
};

const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getRefreshConsoleData: (data) =>
    dispatch(dashboardActions.getRefreshConsoleData(data)),
  updateConsoleViewTypePreference: (consoleId, viewTypeId) =>
    dispatch(
      dashboardActions.updateConsoleViewTypePreference(consoleId, viewTypeId)
    ),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(Panel);
