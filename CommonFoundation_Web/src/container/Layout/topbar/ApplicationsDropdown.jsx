import React, { useState } from "react";
import { useTranslation } from "react-i18next";
import DownIcon from "mdi-react/ChevronDownIcon";
import {
  Dropdown,
  DropdownToggle,
  DropdownItem,
  DropdownMenu,
} from "reactstrap";
import { getDecryptPayload } from "../../../system";

const ApplicationsDropdown = (props) => {
  const { t } = useTranslation("common");

  const payload = getDecryptPayload();

  const applicationsListFromServer =
    payload.user && payload.user.allowedApplications;

  const [applicationDropdown, setApplicationDropdown] = useState(false);
  const toggleApplicationDropdown = () => {
    setApplicationDropdown(!applicationDropdown);
  };

  return (
    <Dropdown
      className="topbar__collapse topbar__collapse--language "
      isOpen={applicationDropdown}
      toggle={() => {
        toggleApplicationDropdown();
      }}
    >
      <DropdownToggle nav className="topbar__btn nav-dropdown-title">
        {t(props.applicationDropdownTitle)}
        <DownIcon className="topbar__icon" />
      </DropdownToggle>
      <DropdownMenu className="nav-dropdown" right>
        {/*eslint-disable-next-line*/}
        {
          // eslint-disable-next-line
          props.Applications.map((application, index) => {
            if (
              applicationsListFromServer &&
              applicationsListFromServer.includes(application.title)
            ) {
              return (
                <DropdownItem
                  key={index}
                  className="topbar__language-btn  nav-dropdown-button cursor_pointer"
                  onClick={() => {
                    props.addApplicationToContainer(application.tabId);
                    props.setApplicationDropdownTitle(application.title);
                  }}
                >
                  <span className="topbar__language-btn-title py-1 nav-dropdown-button">
                    {t(application.title)}
                  </span>
                </DropdownItem>
              );
            }
          })
        }
      </DropdownMenu>
    </Dropdown>
  );
};

export default ApplicationsDropdown;
