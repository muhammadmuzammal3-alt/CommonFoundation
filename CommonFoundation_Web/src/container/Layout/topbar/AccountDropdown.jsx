import React, { useState} from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import DownIcon from "mdi-react/ChevronDownIcon";
import { Link, useHistory } from "react-router-dom";
import { loginActions } from "../../../redux/actions";
import {
  Dropdown,
  DropdownToggle,
  DropdownItem,
  DropdownMenu,
} from "reactstrap";
import {navigateToLogin} from "../../../system"

const AccountDropdown = (props) => {
  const { t } = useTranslation("common");

  const history = useHistory();

  const [dropdown, setDropdown] = useState(false);
  const toggleDropdown = () => {
    setDropdown(!dropdown);
  };

  let userName = props.authentication.userName;
  userName =
    userName.charAt(0).toUpperCase() + userName.substring(1, userName.length);

  const logout = () => {
    loginActions.logout().then(() => {
      navigateToLogin(history);
    });
  };

  return (
    <Dropdown
      className="topbar__collapse topbar__collapse--language dropdown-alignment"
      isOpen={dropdown}
      toggle={() => {
        toggleDropdown();
      }}
    >
      <DropdownToggle nav className="topbar__btn nav-dropdown-title">
        {userName}
        <DownIcon className="topbar__icon" />
      </DropdownToggle>
      <DropdownMenu className="nav-dropdown" right>
        <DropdownItem className="topbar__language-btn  nav-dropdown-button cursor_pointer">
          <Link
            to="/change_password"
            className="topbar__language-btn-title py-1"
          >
            {t("change_password")}
          </Link>
        </DropdownItem>
        <DropdownItem className="topbar__language-btn  nav-dropdown-button cursor_pointer">
          <Link
            to={{
              pathname: "/Locale",
              state: { name: "preferences" },
            }}
            className="topbar__language-btn-title py-1"
          >
            {t("locale")}
          </Link>
        </DropdownItem>
        <DropdownItem
          className="topbar__language-btn  nav-dropdown-button cursor_pointer"
          onClick={() => {
            logout();
          }}
        >
          <span className="topbar__language-btn-title py-1 nav-dropdown-button">
            {t("logout")}
          </span>
        </DropdownItem>
      </DropdownMenu>
    </Dropdown>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    authentication: state.authentication,
  };
};

// mapping action and store the function via props
export default connect(mapStateToProps)(AccountDropdown);
