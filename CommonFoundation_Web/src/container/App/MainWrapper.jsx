import React, { Fragment } from "react";
import { connect } from "react-redux";
import classNames from "classnames";

const wrapperClass = (customizer) => {
  classNames({
    wrapper: true,
    "squared-corner-theme": customizer.squaredCorners,
    "blocks-with-shadow-theme": customizer.withBoxShadow,
    "top-navigation": customizer.topNavigation,
  });
};

const MainWrapper = ({ theme, customizer, children ,rtl }) => {

  const direction = rtl.direction;

  return (
    <Fragment>
      <div className={`${theme.className} ${direction}-support`} dir={direction}>
        <div className={wrapperClass(customizer)}>{children}</div>
      </div>
    </Fragment>
  );
};

const mapStateToProps = (state) => {
  return {
    rtl: state.rtl,
    theme: state.theme,
    customizer: state.customizer,
  };
};

export default connect(mapStateToProps)(MainWrapper);
