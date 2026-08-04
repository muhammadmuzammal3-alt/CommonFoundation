import React, { useEffect, useState } from "react";
import { Collapse } from "reactstrap";
import { useTranslation } from "react-i18next";
import DownIcon from "mdi-react/ChevronDownIcon";
import {getItemFromStorage,setItemToStorage} from "../../../system"

const GbLng = () => (
  <span className="topbar__language-btn-title">
    <span>English</span>
  </span>
);

const ElLng = () => (
  <span className="topbar__language-btn-title">
    <span>Greek</span>
  </span>
);

const TopbarLanguage = () => {
  const { i18n } = useTranslation("common");
  const [isCollapsed, setIsCollapsed] = useState(false);
  const [mainButtonContent, setMainButtonContent] = useState(<GbLng />);

  const toggleLanguage = () => {
    setIsCollapsed(!isCollapsed);
  };

  const changeLanguage = (lng) => {
    setItemToStorage("locale", lng || "en");
    i18n.changeLanguage(lng).then(() => {});
  };

  useEffect(() => {
    const language = getItemFromStorage("locale");
    switch (language) {
      case "en":
        setMainButtonContent(<GbLng />);
        break;
      case "el":
        setMainButtonContent(<ElLng />);
        break;
      default:
        setMainButtonContent(<GbLng />);
        break;
    }
    setIsCollapsed(false);
    // eslint-disable-next-line
  }, [getItemFromStorage("locale")]);

  return (
    <div className="topbar__collapse topbar__collapse--language">
      <button className="topbar__btn" type="button" onClick={toggleLanguage}>
        {mainButtonContent}
        <DownIcon className="topbar__icon" />
      </button>
      {isCollapsed && (
        <button
          className="topbar__back"
          type="button"
          onClick={toggleLanguage}
        />
      )}
      <Collapse
        isOpen={isCollapsed}
        className="topbar__collapse-content topbar__collapse-content--language"
      >
        <button
          className="topbar__language-btn"
          type="button"
          onClick={() => changeLanguage("en")}
        >
          <GbLng />
        </button>
        <button
          className="topbar__language-btn"
          type="button"
          onClick={() => changeLanguage("el")}
        >
          <ElLng />
        </button>
      </Collapse>
    </div>
  );
};

export default TopbarLanguage;
